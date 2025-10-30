namespace RegressionLab;

public static class DateUtils
{
    public static int OverlapMinutes(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
    {
        var normalizedStart1 = start1 < end1 ? start1 : end1;
        var normalizedEnd1 = start1 < end1 ? end1 : start1;
        var normalizedStart2 = start2 < end2 ? start2 : end2;
        var normalizedEnd2 = start2 < end2 ? end2 : start2;

        var overlapStart = normalizedStart1 > normalizedStart2 ? normalizedStart1 : normalizedStart2;
        var overlapEnd = normalizedEnd1 < normalizedEnd2 ? normalizedEnd1 : normalizedEnd2;

        if (overlapStart >= overlapEnd)
            return 0;

        return (int)Math.Floor((overlapEnd - overlapStart).TotalMinutes);
    }
}