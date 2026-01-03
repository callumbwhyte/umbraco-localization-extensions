using Umbraco.Cms.Core.Services;

namespace Our.Umbraco.Extensions.Localization
{
    public static class LocalizationServiceExtensions
    {
        public static string? GetFallbackLanguageIsoCode(this ILocalizationService localizationService, string? culture)
        {
            var language = localizationService.GetLanguageByIsoCode(culture);

#if NET8_0_OR_GREATER
            if (language?.FallbackIsoCode != null)
            {
                return language.FallbackIsoCode;
            }
#else
            if (language?.FallbackLanguageId != null)
            {
                return localizationService.GetLanguageIsoCodeById(language.FallbackLanguageId.Value);
            }
#endif

            return localizationService.GetDefaultLanguageIsoCode();
        }
    }
}