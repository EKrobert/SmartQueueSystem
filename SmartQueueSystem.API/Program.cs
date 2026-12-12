using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SmartQueue.API.Configuration;
using SmartQueue.API.Data;
using SmartQueue.API.Middlewares;
using SmartQueue.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers + enums en texte dans le JSON ("WAITING" au lieu de 0)
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Base de données PostgreSQL (colonnes en snake_case)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
       .UseSnakeCaseNamingConvention());

// Services métier
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<OrganizationService>();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<CounterService>();
builder.Services.AddScoped<CounterAgentService>();
builder.Services.AddScoped<QrCodeService>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// app.UseAuthentication();   // à activer quand on fera le JWT
// app.UseAuthorization();

app.MapControllers();

app.Run();