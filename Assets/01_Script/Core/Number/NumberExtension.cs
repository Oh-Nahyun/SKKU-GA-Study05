using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    // 1,000배마다 붙는 단위. 첫 칸은 1,000 미만이라 단위가 없다.
    private static readonly string[] Units =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 숫자가 아니거나 무한대면 줄이지 않고 그대로 적는다
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        // 1,000 미만이 될 때까지 1,000으로 나누며 단위를 올린다
        int unitIndex = 0;
        double scaled = value;
        while (Math.Abs(scaled) >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        while (true)
        {
            // 줄인 값의 크기에 맞는 소수 자리로 반올림한다
            int decimals = GetDecimals(scaled, unitIndex);
            double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

            // 반올림으로 자릿수가 늘었으면 늘어난 크기에 맞는 소수 자리로 다시 반올림한다
            int roundedDecimals = GetDecimals(rounded, unitIndex);
            if (roundedDecimals != decimals)
            {
                decimals = roundedDecimals;
                rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
            }

            // 반올림해서 1,000이 되었으면 다음 단위로 올려 다시 계산한다
            if (Math.Abs(rounded) >= 1000 && unitIndex < Units.Length - 1)
            {
                scaled /= 1000;
                unitIndex++;
                continue;
            }

            // 기기 언어와 관계없이 마침표 소수점으로 적고 단위를 붙인다
            return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
        }
    }

    // 줄인 값의 크기에 따라 적을 소수 자리 수를 정한다.
    private static int GetDecimals(double scaled, int unitIndex)
    {
        // 단위가 없는 1,000 미만은 소수 없이 적는다
        if (unitIndex == 0)
        {
            return 0;
        }

        // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리로 적는다
        double abs = Math.Abs(scaled);
        if (abs >= 100)
        {
            return 0;
        }

        if (abs >= 10)
        {
            return 1;
        }

        return 2;
    }
}
