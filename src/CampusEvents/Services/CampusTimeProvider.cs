namespace CampusEvents.Services;
public sealed class CampusTimeProvider : TimeProvider
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.CreateCustomTimeZone("Campus-UTC-04", TimeSpan.FromHours(-4), "Campus UTC-04", "Campus UTC-04");
    public override TimeZoneInfo LocalTimeZone => Zone;
}
