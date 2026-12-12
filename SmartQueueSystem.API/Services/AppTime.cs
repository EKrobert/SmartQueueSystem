namespace SmartQueue.API.Services;

public class AppTime(IConfiguration config)
{
    private readonly TimeZoneInfo _tz =
        TimeZoneInfo.FindSystemTimeZoneById(config["Timezone"] ?? "Africa/Casablanca");

    public TimeZoneInfo Zone => _tz;

    public DateOnly Today()
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _tz));

    public DateTime StartOfDayUtc(DateOnly d)
        => TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(d.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified), _tz);
}