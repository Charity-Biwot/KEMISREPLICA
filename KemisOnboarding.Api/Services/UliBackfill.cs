using KemisOnboarding.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace KemisOnboarding.Api.Services;

public static class UliBackfill
{
    /// <summary>Gives every learner without a ULI one. Safe to run more than once.</summary>
    public static async Task<int> RunAsync(ApplicationDbContext db, CancellationToken ct = default)
    {
        var learners = await db.Learners
            .Include(l => l.Institution)
            .Where(l => l.Uli == null)
            .ToListAsync(ct);

        if (learners.Count == 0)
            return 0;

        var used = (await db.Learners
                .Where(l => l.Uli != null)
                .Select(l => l.Uli!)
                .ToListAsync(ct))
            .ToHashSet();

        var updated = 0;

        foreach (var learner in learners)
        {
            var code = KenyaCounties.GetCode(learner.Institution?.County);
            if (code == null) continue;

            string uli;
            do
            {
                uli = UliGenerator.Generate(learner.CreatedAt.Year, code);
            }
            while (!used.Add(uli));

            learner.Uli = uli;
            updated++;
        }

        await db.SaveChangesAsync(ct);
        return updated;
    }
}