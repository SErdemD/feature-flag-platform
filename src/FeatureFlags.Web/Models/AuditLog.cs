namespace FeatureFlags.Web.Models;

public class AuditLog
{
    public int Id { get; set; }
    public string FlagKey { get; set; } = "";
    public string Action { get; set; } = "";   // CREATE, UPDATE, ENABLE, DISABLE, DELETE
    public string Detail { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;   // Npgsql yalnızca UTC kabul eder
}
