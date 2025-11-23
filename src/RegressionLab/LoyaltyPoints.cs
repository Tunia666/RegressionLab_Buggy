namespace RegressionLab;

public class LoyaltyPoints
{
    private readonly List<(DateTime month, int points)> _entries = new();

    public void AddPoints(DateTime month, int points)
    {
        if (points <= 0) return;
        _entries.Add((new DateTime(month.Year, month.Month, 1), points));
    }

    public int Spend(DateTime onMonth, int requested)
    {
        if (requested <= 0) return 0;

        ExpireOldPoints(onMonth);

        int spent = 0;

        for (int i = 0; i < _entries.Count && spent < requested; i++)
        {
            var (m, p) = _entries[i];
            if (p <= 0) continue;

            int use = Math.Min(p, requested - spent);
            spent += use;
            _entries[i] = (m, p - use);
        }

        _entries.RemoveAll(e => e.points <= 0);

        return spent;
    }

    public int Balance(DateTime onMonth)
    {
        ExpireOldPoints(onMonth);

        return _entries.Sum(e => e.points);
    }

    private void ExpireOldPoints(DateTime onMonth)
    {
        var currentMonth = new DateTime(onMonth.Year, onMonth.Month, 1);

        _entries.RemoveAll(e => e.month.AddMonths(3) <= currentMonth);
    }
}

