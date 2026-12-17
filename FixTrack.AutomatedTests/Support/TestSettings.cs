namespace FixTrack.AutomatedTests.Support;

public static class TestSettings
{
    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("FIXTRACK_BASE_URL") ?? "http://localhost:5000";

    public static string ResidentEmail => Required("FIXTRACK_RESIDENT_EMAIL");
    public static string ResidentPassword => Required("FIXTRACK_RESIDENT_PASSWORD");
    public static string OfficialEmail => Required("FIXTRACK_OFFICIAL_EMAIL");
    public static string OfficialPassword => Required("FIXTRACK_OFFICIAL_PASSWORD");
    public static string MaintenanceEmail => Required("FIXTRACK_MAINTENANCE_EMAIL");
    public static string MaintenancePassword => Required("FIXTRACK_MAINTENANCE_PASSWORD");
    public static string AdminEmail => Required("FIXTRACK_ADMIN_EMAIL");
    public static string AdminPassword => Required("FIXTRACK_ADMIN_PASSWORD");

    public static string Required(string name) =>
        Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"Set environment variable {name} before running the tests.");
}
