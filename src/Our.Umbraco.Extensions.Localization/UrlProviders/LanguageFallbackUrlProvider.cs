using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;

namespace Our.Umbraco.Extensions.Localization.UrlProviders
{
    internal class LanguageFallbackUrlProvider : DefaultUrlProvider
    {
        private readonly ILocalizationService _localizationService;

        public LanguageFallbackUrlProvider(IOptionsMonitor<RequestHandlerSettings> requestSettings, ILogger<DefaultUrlProvider> logger, ISiteDomainMapper siteDomainMapper, IUmbracoContextAccessor umbracoContextAccessor, UriUtility uriUtility, ILocalizationService localizationService)
            : base(requestSettings, logger, siteDomainMapper, umbracoContextAccessor, uriUtility, localizationService)
        {
            _localizationService = localizationService;
        }

        public override UrlInfo? GetUrl(IPublishedContent content, UrlMode mode, string? culture, Uri current)
        {
            var url = base.GetUrl(content, mode, culture, current);

            if (url?.IsUrl == true)
            {
                return url;
            }

            var fallbackCulture = _localizationService.GetFallbackLanguageIsoCode(culture);

            return base.GetUrl(content, mode, fallbackCulture, current);
        }
    }
}