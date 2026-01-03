using Our.Umbraco.Extensions.Localization.UrlProviders;
using Umbraco.Cms.Core.Routing;

namespace Our.Umbraco.Extensions.Localization
{
    public static class UrlProviderCollectionBuilderExtensions
    {
        public static void FallbackToLanguage(this UrlProviderCollectionBuilder builder)
        {
            builder.Append<LanguageFallbackUrlProvider>();
        }
    }
}