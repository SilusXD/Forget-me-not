using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public sealed class LocalizationCatalogTests
{
    [Test]
    public void RussianAndEnglishCatalogsContainTheSameKeys()
    {
        HashSet<string> russian = LocalizationCatalog.Keys(UiLanguage.Russian).ToHashSet();
        HashSet<string> english = LocalizationCatalog.Keys(UiLanguage.English).ToHashSet();

        Assert.That(english, Is.EquivalentTo(russian));
        Assert.That(english, Is.Not.Empty);
    }

    [Test]
    public void EveryTranslationIsPresentAndNotBlank()
    {
        foreach (UiLanguage language in new[] { UiLanguage.Russian, UiLanguage.English })
        {
            foreach (string key in LocalizationCatalog.Keys(language))
                Assert.That(LocalizationCatalog.Get(language, key), Is.Not.Null.And.Not.Empty, $"{language}: {key}");
        }
    }

    [Test]
    public void AllTutorialStepsAreLocalized()
    {
        for (int step = 1; step <= 12; step++)
        {
            string key = $"{UiText.TrainingStepPrefix}{step:00}";
            Assert.That(LocalizationCatalog.Get(UiLanguage.Russian, key), Does.Contain($"{step}."));
            Assert.That(LocalizationCatalog.Get(UiLanguage.English, key), Does.Contain($"{step}."));
        }
    }

    [Test]
    public void MissingKeyIsReportedExplicitly()
    {
        Assert.Throws<KeyNotFoundException>(() => LocalizationCatalog.Get(UiLanguage.English, "missing.key"));
    }
}
