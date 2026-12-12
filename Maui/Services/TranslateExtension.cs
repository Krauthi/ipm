using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace iPMCloud.Mobile.Services
{
    /// <summary>
    /// XAML MarkupExtension zum Binden übersetzter Texte an die aktuell gewählte Sprache.
    ///
    /// Verwendung in XAML:
    ///   xmlns:loc="clr-namespace:iPMCloud.Mobile.Services"
    ///   Text="{loc:Translate Key=Login}"
    ///
    /// Der Text aktualisiert sich automatisch, sobald die Sprache über
    /// <see cref="LocalizationResourceManager.SetCulture"/> gewechselt wird.
    /// </summary>
    [ContentProperty(nameof(Key))]
    public class TranslateExtension : IMarkupExtension<BindingBase>
    {
        public string Key { get; set; }

        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = $"[{Key}]",
                Source = LocalizationResourceManager.Instance,
            };
        }

        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        {
            return ProvideValue(serviceProvider);
        }
    }
}
