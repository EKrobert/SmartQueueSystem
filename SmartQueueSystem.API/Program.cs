using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SmartQueue.API.Configuration;
using SmartQueue.API.Data;
using SmartQueue.API.Events;
using SmartQueue.API.Exceptions;
using SmartQueue.API.Hubs;
using SmartQueue.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Fichier local avec les secrets (ignoré par Git)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
       .UseSnakeCaseNamingConvention());

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwt.Secret)),
            NameClaimType = "sub",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };
        o.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                var id = long.Parse(ctx.Principal!.FindFirstValue("sub")!);
                var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var enabled = await db.Users.AnyAsync(u => u.Id == id && u.Active
                    && (u.Organization == null || u.Organization.Active));
                if (!enabled) ctx.Fail("Compte désactivé");
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .SetIsOriginAllowed(_ => true)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

builder.Services.AddSignalR();
builder.Services.AddSingleton<ITicketEventPublisher, SignalRTicketEventPublisher>();

builder.Services.AddSingleton<AppTime>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<CounterService>();
builder.Services.AddScoped<CounterAgentService>();
builder.Services.AddScoped<QrCodeService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<DisplayService>();
builder.Services.AddScoped<StatsService>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.MapHub<TicketHub>("/hubs/tickets");

await DataSeeder.RunAsync(app.Services);

app.Run();