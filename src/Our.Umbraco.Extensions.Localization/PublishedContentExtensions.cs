using Microsoft.Extensions.DependencyInjection;
#if NET8_0_OR_GREATER
using Umbraco.Cms.Core.DependencyInjection;
#endif
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services;
#if NET6_0 || NET7_0
using Umbraco.Cms.Web.Common.DependencyInjection;
#endif
using Umbraco.Extensions;

namespace Our.Umbraco.Extensions.Localization
{
    public static class PublishedContentExtensions
    {
        public static string? NameOrDefault(this IPublishedContent content)
        {
            var name = content?.Name();

            if (string.IsNullOrWhiteSpace(name) == false)
            {
                return name;
            }

            var localizationService = StaticServiceProvider.Instance.GetService<ILocalizationService>();

            var fallbackCulture = localizationService?.GetFallbackLanguageIsoCode(null);

            return content?.Name(fallbackCulture);
        }
    }
}