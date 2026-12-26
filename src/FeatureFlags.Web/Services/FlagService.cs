using FeatureFlags.Web.Data;
using FeatureFlags.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlags.Web.Services;

public class FlagService(AppDbContext db)
{
    public Task<List<Flag>> GetAllAsync() => db.Flags.OrderBy(f => f.Key).ToListAsync();
    public Task<Flag?> GetAsync(int id) => db.Flags.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
    public Task<bool> ExistsAsync(int id) => db.Flags.AnyAsync(f => f.Id == id);
    public Task<bool> KeyExistsAsync(string key, int exceptId = 0) =>
        db.Flags.AnyAsync(f => f.Key == key && f.Id != exceptId);

    public async Task CreateAsync(Flag flag)
    {
        db.Flags.Add(flag);
        Log(flag.Key, "CREATE", Describe(flag));
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Flag flag)
    {
        db.Flags.Update(flag);
        Log(flag.Key, "UPDATE", Describe(flag));
        await db.SaveChangesAsync();
    }

    public async Task ToggleAsync(int id)
    {
        var flag = await db.Flags.FindAsync(id) ?? throw new KeyNotFoundException($"Flag {id} bulunamadı");
        flag.Enabled = !flag.Enabled;
        Log(flag.Key, flag.Enabled ? "ENABLE" : "DISABLE", Describe(flag));
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var flag = await db.Flags.FindAsync(id) ?? throw new KeyNotFoundException($"Flag {id} bulunamadı");
        db.Flags.Remove(flag);
        Log(flag.Key, "DELETE", "");
        await db.SaveChangesAsync();
    }

    public async Task<EvaluationResult> EvaluateAsync(string key, UserContext user) =>
        FlagEvaluator.Evaluate(await db.Flags.AsNoTracking().FirstOrDefaultAsync(f => f.Key == key), key, user);

    public Task<List<AuditLog>> GetLogsAsync() =>
        db.AuditLogs.OrderByDescending(l => l.Id).Take(200).ToListAsync();

    private void Log(string key, string action, string detail) =>
        db.AuditLogs.Add(new AuditLog { FlagKey = key, Action = action, Detail = detail });

    private static string Describe(Flag f) =>
        $"{(f.Enabled ? "Açık" : "Kapalı")}, %{f.RolloutPercent}, " +
        (string.IsNullOrEmpty(f.SegmentAttribute) ? "herkes" : $"{f.SegmentAttribute} = {f.SegmentValue}");
}
