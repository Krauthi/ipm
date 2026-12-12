using Google.Cloud.Translation.V2;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace iPMCloud.Mobile.Services
{
    /// <summary>
    /// Zentrale Verwaltung der aktuell aktiven Sprache (Kultur) der App.
    /// Stellt übersetzte Strings über einen Indexer bereit, der an XAML gebunden werden kann
    /// (siehe <see cref="TranslateExtension"/>), und benachrichtigt alle Bindings beim Sprachwechsel.
    ///
    /// WICHTIG: Die Sprache wird NICHT vom Gerät/Betriebssystem oder lokalen Nutzereinstellungen
    /// bestimmt, sondern zentral vom Backend gesteuert:
    /// - AppModel.Instance.AppControll.translation == true -&gt; Übersetzung ist erlaubt.
    /// - AppModel.Instance.AppControll.lang                -&gt; vom Backend vorgegebene Zielsprache.
    /// - AppModel.Instance.Lang.lang                        -&gt; die in der App zuletzt angewendete/gespeicherte Sprache.
    /// Ist AppControll.translation == false oder keine passende Übersetzung vorhanden, wird immer
    /// Deutsch (Default) verwendet. Siehe <see cref="ApplyLanguage"/>, aufgerufen aus AppModel.
    ///
    /// Erweiterung um weitere Sprachen: einfach eine neue "AppResources.&lt;kultur&gt;.resx" Datei unter
    /// Resources/Strings anlegen (z.B. AppResources.fr.resx für Französisch) und die Kultur unten in
    /// <see cref="SupportedCultures"/> ergänzen. Es ist keine weitere Codeänderung nötig.
    /// </summary>
    public sealed class LocalizationResourceManager : INotifyPropertyChanged
    {
        /// <summary>
        /// Default-/Fallback-Sprache, wenn keine Übersetzung erlaubt ist oder die vom Backend
        /// vorgegebene Sprache (noch) nicht unterstützt wird.
        /// </summary>
        public static readonly CultureInfo DefaultCulture = new CultureInfo("de");
        public static readonly CultureInfo DefaultCultureOut = new CultureInfo("en");

        private static readonly Lazy<LocalizationResourceManager> _instance =
            new Lazy<LocalizationResourceManager>(() => new LocalizationResourceManager());

        public static LocalizationResourceManager Instance => _instance.Value;

        private readonly ResourceManager _resourceManager;

        /// <summary>
        /// Die aktuell unterstützten Sprachen der App. Neue Sprachen hier ergänzen,
        /// sobald die zugehörige AppResources.&lt;kultur&gt;.resx Datei existiert.
        /// </summary>
        public static readonly IReadOnlyList<CultureInfo> SupportedCultures = new[]
        {
            DefaultCulture, // "de" - Default / Fallback (neutrale Resx-Datei)
            new CultureInfo("ar"),
            new CultureInfo("bg"),
            new CultureInfo("cs"),
            new CultureInfo("da"),
            new CultureInfo("en"),
            new CultureInfo("es"),
            new CultureInfo("fi"),
            new CultureInfo("fr"),
            new CultureInfo("ga"),
            new CultureInfo("hr"),
            new CultureInfo("hu"),
            new CultureInfo("hy"),
            new CultureInfo("id"),
            new CultureInfo("it"),
            new CultureInfo("nl"),
            new CultureInfo("no"),
            new CultureInfo("pl"),
            new CultureInfo("pt"),
            new CultureInfo("ro"),
            new CultureInfo("ru"),
            new CultureInfo("si"),
            new CultureInfo("sk"),
            new CultureInfo("sq"),
            new CultureInfo("sr"),
            new CultureInfo("sv"),
            new CultureInfo("tr"),
            new CultureInfo("uk"),
            new CultureInfo("zh-TW"),
        };

        public event PropertyChangedEventHandler PropertyChanged;

        private CultureInfo _currentCulture = DefaultCulture;

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            private set
            {
                if (Equals(_currentCulture, value))
                    return;

                _currentCulture = value;
                CultureInfo.CurrentUICulture = value;
                CultureInfo.CurrentCulture = value;

                // Benachrichtigt alle über den Indexer gebundenen Controls, dass sich die Übersetzung geändert hat.
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            }
        }

        /// <summary>
        /// Indexer, der für Bindings in XAML verwendet wird: {loc:Translate Key=MyKey}
        /// Kann auch direkt aus C#-Code heraus aufgerufen werden: LocalizationResourceManager.Instance["MyKey"]
        /// bzw. GetValue("MyKey") - z.B. für dynamisch im Code erzeugte Elemente (Label.Text = ...).
        /// </summary>
        public string this[string key] => GetValue(key);

        private LocalizationResourceManager()
        {
            _resourceManager = new ResourceManager(
                "iPMCloud.Mobile.Resources.Strings.AppResources",
                typeof(LocalizationResourceManager).Assembly);

            CultureInfo.CurrentUICulture = _currentCulture;
            CultureInfo.CurrentCulture = _currentCulture;
        }

        public string GetValue(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            try
            {
                return _resourceManager.GetString(key, _currentCulture) ?? key;
            }
            catch (Exception)
            {
                return key;
            }
        }

        /// <summary>
        /// Wendet die vom Backend vorgegebene Sprache an. Wird von AppModel aufgerufen,
        /// u.a. direkt nach dem Start (sobald AppControll/Lang geladen wurden), nach dem
        /// Login sowie immer dann, wenn sich AppControll.lang/translation durch einen
        /// Sync mit dem Backend ändert.
        /// </summary>
        /// <param name="translationEnabled">Entspricht AppModel.Instance.AppControll.translation.</param>
        /// <param name="langCode">Entspricht AppModel.Instance.Lang.lang (Sprachcode vom Backend).</param>
        public void ApplyLanguage(bool translationEnabled, string langCode)
        {
            var targetCulture = translationEnabled
                ? (FindSupportedCulture(langCode) ?? DefaultCulture)
                : DefaultCulture;

            //if(!string.IsNullOrEmpty(langCode) && langCode != "de" && FindSupportedCulture(langCode) == null)
            //{
            //    targetCulture = DefaultCultureOut;
            //}

            CurrentCulture = targetCulture;
        }

        private static CultureInfo FindSupportedCulture(string languageCode)
        {
            if (string.IsNullOrEmpty(languageCode))
                return null;

            foreach (var culture in SupportedCultures)
            {
                if (string.Equals(culture.Name, languageCode, StringComparison.OrdinalIgnoreCase))
                    return culture;
            }

            foreach (var culture in SupportedCultures)
            {
                if (string.Equals(culture.TwoLetterISOLanguageName, languageCode, StringComparison.OrdinalIgnoreCase))
                    return culture;
            }

            return null;
        }
    }
}
