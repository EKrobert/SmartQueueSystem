namespace SmartQueue.API.Enums;

public enum StatsPeriod
{
    TODAY,
    WEEK,
    MONTH
}

public static class StatsPeriodExtensions
{
    public static int Days(this StatsPeriod period) => period switch
    {
        StatsPeriod.TODAY => 1,
        StatsPeriod.WEEK => 7,
        StatsPeriod.MONTH => 30,
        _ => throw new ArgumentOutOfRangeException(nameof(period))
    };
}