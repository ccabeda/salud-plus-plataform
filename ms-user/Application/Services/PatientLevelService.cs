using Domain.Enums;

namespace Application.Services;

public static class PatientLevelService
{
    public static int NormalizePoints(int points)
    {
        return Math.Max(points, 0);
    }

    public static string ResolveLevelName(int points)
    {
        var level = ResolveLevel(points);
        return level.ToString();
    }

    public static PatientLevel ResolveLevel(int points)
    {
        var normalizedPoints = NormalizePoints(points);

        if (normalizedPoints <= 100)
        {
            return PatientLevel.Bronze;
        }

        if (normalizedPoints <= 300)
        {
            return PatientLevel.Silver;
        }

        if (normalizedPoints <= 600)
        {
            return PatientLevel.Gold;
        }

        return PatientLevel.Platinum;
    }
}
