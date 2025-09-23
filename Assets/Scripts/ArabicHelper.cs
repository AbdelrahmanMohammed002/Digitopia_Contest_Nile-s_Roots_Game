using ArabicSupport;

public static class ArabicHelper
{
    public static string Shape(string input)
    {
        return ArabicFixer.Fix(input);
    }
}

