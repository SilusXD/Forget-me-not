using System;
using UnityEngine;

public static class Localization
{
    private const string LanguagePreference = "ui.language";

    public static UiLanguage CurrentLanguage { get; private set; } = UiLanguage.Russian;
    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        Changed = null;
        string saved = PlayerPrefs.GetString(LanguagePreference, "ru");
        CurrentLanguage = saved == "en" ? UiLanguage.English : UiLanguage.Russian;
    }

    public static void SetLanguage(UiLanguage language)
    {
        if (CurrentLanguage == language)
            return;

        CurrentLanguage = language;
        PlayerPrefs.SetString(LanguagePreference, language == UiLanguage.English ? "en" : "ru");
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    public static void ToggleLanguage()
    {
        SetLanguage(CurrentLanguage == UiLanguage.Russian ? UiLanguage.English : UiLanguage.Russian);
    }

    public static string Get(string key)
    {
        return LocalizationCatalog.Get(CurrentLanguage, key);
    }
}
