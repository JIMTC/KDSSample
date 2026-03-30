using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Script.Serialization;
using KDSSample.Application.Ports;

namespace KDSSample.Services
{
    public class FileMenuTextLocalizer : IMenuTextLocalizer
    {
        private readonly Dictionary<string, string> _productMap;
        private readonly Dictionary<string, string> _modifierMap;
        private readonly Dictionary<string, string> _uiMap;

        public FileMenuTextLocalizer()
        {
            var language = ReadSetting("menuLanguage", "en-US");
            var fallbackLanguage = ReadSetting("menuFallbackLanguage", "en-US");
            var folder = ReadSetting("menuLocalizationFolder", Path.Combine("Localization", "Menu"));

            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var primaryPath = Path.Combine(basePath, folder, language + ".json");
            var fallbackPath = Path.Combine(basePath, folder, fallbackLanguage + ".json");

            var primary = LoadDictionary(primaryPath);
            var fallback = string.Equals(primaryPath, fallbackPath, StringComparison.OrdinalIgnoreCase)
                ? new MenuLocalizationPayload()
                : LoadDictionary(fallbackPath);

            _productMap = MergeMaps(primary.Products, fallback.Products);
            _modifierMap = MergeMaps(primary.Modifiers, fallback.Modifiers);
            _uiMap = MergeMaps(primary.Ui, fallback.Ui);
        }

        public string LocalizeProductName(string sourceText)
        {
            return Localize(_productMap, sourceText);
        }

        public string LocalizeModifier(string sourceText)
        {
            return Localize(_modifierMap, sourceText);
        }

        public string LocalizeUi(string key)
        {
            return Localize(_uiMap, key);
        }

        private static string Localize(Dictionary<string, string> map, string sourceText)
        {
            if (string.IsNullOrWhiteSpace(sourceText))
            {
                return sourceText;
            }

            if (map.TryGetValue(sourceText, out var translated) && !string.IsNullOrWhiteSpace(translated))
            {
                return translated;
            }

            return sourceText;
        }

        private static string ReadSetting(string key, string fallback)
        {
            var value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static MenuLocalizationPayload LoadDictionary(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new MenuLocalizationPayload();
                }

                var raw = File.ReadAllText(path);
                var serializer = new JavaScriptSerializer();
                var payload = serializer.Deserialize<MenuLocalizationPayload>(raw);
                return payload ?? new MenuLocalizationPayload();
            }
            catch
            {
                return new MenuLocalizationPayload();
            }
        }

        private static Dictionary<string, string> MergeMaps(Dictionary<string, string> primary, Dictionary<string, string> fallback)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            if (fallback != null)
            {
                foreach (var pair in fallback)
                {
                    result[pair.Key] = pair.Value;
                }
            }

            if (primary != null)
            {
                foreach (var pair in primary)
                {
                    result[pair.Key] = pair.Value;
                }
            }

            return result;
        }

        private sealed class MenuLocalizationPayload
        {
            public Dictionary<string, string> Products { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            public Dictionary<string, string> Modifiers { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            public Dictionary<string, string> Ui { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
