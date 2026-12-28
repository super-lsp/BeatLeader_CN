using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using BGLib.Polyglot;
using TMPro;
using UnityEngine;
using System.Linq;

namespace BeatLeader {
    public static class BLLocalization {
        #region Initialize

        private static Language _baseGameLanguage = Language.English;

        internal static void Initialize(SettingsManager settingsmanager) {
            _baseGameLanguage = Localization.Instance.SupportedLanguages.FirstOrDefault(l => l.ToSerializedName() == settingsmanager.settings.misc.language);
            OnBaseGameLanguageDidChange();
        }

        #endregion

        #region Language

        private static BLLanguage _blLanguageAnalog = BLLanguage.English;

        public static BLLanguage GetCurrentLanguage() {
            return PluginConfig.SelectedLanguage == BLLanguage.GameDefault ? _blLanguageAnalog : PluginConfig.SelectedLanguage;
        }

        private static void OnBaseGameLanguageDidChange() {

            _blLanguageAnalog = _baseGameLanguage switch {
                Language.English => BLLanguage.English,
                Language.Russian => BLLanguage.Russian,
                Language.Japanese => BLLanguage.Japanese,
                Language.Simplified_Chinese => BLLanguage.Chinese,
                Language.Traditional_Chinese => BLLanguage.Chinese,
                Language.Korean => BLLanguage.Korean,
                Language.French => BLLanguage.French,
                Language.German => BLLanguage.German,
                Language.Spanish => BLLanguage.Spanish,
                Language.Norwegian => BLLanguage.Norwegian,
                Language.Polish => BLLanguage.Polish,
                Language.Swedish => BLLanguage.Swedish,
                Language.Italian => BLLanguage.Italian,
                _ => BLLanguage.English,
            };
        }

        public static List<BLLanguage> SupportedLanguagesSorted() {
            return new List<BLLanguage> {
                BLLanguage.GameDefault,
                BLLanguage.English,
                BLLanguage.Japanese,
                BLLanguage.Russian,
                BLLanguage.Chinese,
                BLLanguage.Korean,
                BLLanguage.French,
                BLLanguage.German,
                // BLLanguage.Spanish,
                // BLLanguage.Norwegian,
                BLLanguage.Polish,
                BLLanguage.Swedish,
                BLLanguage.Italian,
                BLLanguage.MinecraftEnchantment
            };
        }

        public static string GetLanguageName(BLLanguage language) {
            return language switch {
                BLLanguage.GameDefault => "跟随游戏",
                BLLanguage.English => "英语",
                BLLanguage.Japanese => "日语",
                BLLanguage.Russian => "俄语",
                BLLanguage.Chinese => "简体中文",
                BLLanguage.Korean => "韩语",
                BLLanguage.French => "法语",
                BLLanguage.German => "德语",
                BLLanguage.Spanish => "西班牙语",
                BLLanguage.Norwegian => "挪威语",
                BLLanguage.Polish => "波兰语",
                BLLanguage.Swedish => "瑞典语",
                BLLanguage.Italian => "意大利语",
                BLLanguage.MinecraftEnchantment => "Minecraft 附魔字体",
                _ => "未知"
            };
        }

        #endregion

        #region Translations

        private const string LocalizationResourcePath = Plugin.ResourcesPath + ".Localization.json";
        private static readonly Dictionary<string, string> translations = new();
        private static BLLanguage _lastUsedLanguage = BLLanguage.GameDefault;

        private static void UpdateTranslationsIfNeeded(BLLanguage language) {
            if (_lastUsedLanguage == language) return;

            translations.Clear();

            if (JObject.Parse(ResourcesUtils.GetEmbeddedResourceText(LocalizationResourcePath))["Tokens"] is JArray tokensArray) {
                foreach (var tokenObject in tokensArray) {
                    var token = tokenObject.Value<string>("Token");
                    if (token == null || tokenObject["Translations"] is not JObject translationsObject) continue;
                    var translation = translationsObject[language.ToString()]?.Value<string>() ?? translationsObject["English"]?.Value<string>();
                    if (translation == null) continue;
                    translations[token] = translation;
                }
            }

            _lastUsedLanguage = language;
        }

        public static bool IsValidToken(string? token) {
            UpdateTranslationsIfNeeded(GetCurrentLanguage());
            return token != null && translations.ContainsKey(token);
        }

        public static string GetTranslation(string token) {
            UpdateTranslationsIfNeeded(GetCurrentLanguage());
            return translations.ContainsKey(token) ? translations[token] : token;
        }

        public static string GetTranslationWithFont(string token) {
            UpdateTranslationsIfNeeded(GetCurrentLanguage());
            if (!translations.ContainsKey(token)) return token;
            var fontAsset = GetLanguageFont();
            return fontAsset != null ? $"<font={fontAsset.name}>{translations[token]}</font>" : translations[token];
        }

        #endregion

        #region Fonts

        private static Material _defaultFontMaterial;
        private static bool _defaultFontInitialized;

        private static void LazyInitDefaultFont(TMP_Text textComponent) {
            if (_defaultFontInitialized) return;
            _defaultFontMaterial = textComponent.fontSharedMaterial;
            _defaultFontInitialized = true;
        }

        public static void UpdateFontAsset(TMP_Text textComponent) {
            LazyInitDefaultFont(textComponent);

            var fontAsset = GetLanguageFont();
            textComponent.font = fontAsset;
            if (fontAsset == null) {
                textComponent.fontSharedMaterial = _defaultFontMaterial;
            }
        }

        public static TMP_FontAsset? GetLanguageFont() {
            return GetCurrentLanguage() switch {
                BLLanguage.Japanese => BundleLoader.NotoSansJPFontAsset,
                BLLanguage.Russian => BundleLoader.NotoSansFontAsset,
                BLLanguage.Chinese => BundleLoader.NotoSansSCFontAsset,
                BLLanguage.Korean => BundleLoader.NotoSansKRFontAsset,
                BLLanguage.Polish => BundleLoader.NotoSansFontAsset,
                BLLanguage.MinecraftEnchantment => BundleLoader.MinecraftEnchantmentFontAsset,
                BLLanguage.English => default,
                _ => default
            };
        }

        #endregion
    }
}