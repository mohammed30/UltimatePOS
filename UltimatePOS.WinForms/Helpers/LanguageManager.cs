using System.Globalization;

namespace UltimatePOS.WinForms.Helpers;

public static class LanguageManager
{
    public static string CurrentLanguage { get; private set; } = "en";

    public static void SetLanguage(string lang)
    {
        CurrentLanguage = lang;
        var culture = new CultureInfo(lang == "ar" ? "ar-SA" : "en-US");
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }

    public static bool IsArabic => CurrentLanguage == "ar";
}
