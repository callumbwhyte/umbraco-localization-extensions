using System;
using System.Collections.Generic;
using System.Linq;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models.ContentEditing;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services;
using Umbraco.Extensions;

namespace Our.Umbraco.Extensions.Localization.Handlers
{
    internal class LanguageRestrictionsHandler : INotificationHandler<SendingContentNotification>
    {
        private readonly IContentService _contentService;

        public LanguageRestrictionsHandler(IContentService contentService)
        {
            _contentService = contentService;
        }

        public void Handle(SendingContentNotification notification)
        {
            if (notification.Content.IsElement || notification.Content.Variants.Count() <= 1)
            {
                return;
            }

            var allowedCultures = GetAllowedCultures(notification.Content, notification.UmbracoContext.Domains);

            notification.Content.Variants = notification.Content.Variants.Where(x =>
            {
                return allowedCultures.Contains(x.Language?.IsoCode)
                    || x.Language?.IsDefault == true
                    || x.Language?.IsMandatory == true
                    || x.State != ContentSavedState.NotCreated;
            });
        }

        private IEnumerable<string> GetAllowedCultures(ContentItemDisplay content, IDomainCache? domainCache)
        {
            var path = content.Path;

            // new content and blueprints have no domains
            // use the parent node path instead
            if (content.Id == 0 || string.IsNullOrWhiteSpace(path))
            {
                // allow default for content with no parent (i.e. root nodes)
                if (content.ParentId < 1)
                {
                    return [];
                }

                var parent = _contentService.GetById(content.ParentId!.Value);

                if (parent != null)
                {
                    path = parent.Path;
                }
            }

            // get all cultures for all domains
            var cultures = domainCache?.GetAll(true)
                .Where(x => x.Culture != null)
                .GroupBy(x => x.ContentId, x => x.Culture!)
                .ToDictionary(x => x.Key, x => x.Distinct());

            // split the path into a list of IDs, reversed to search up the tree
            var parts = path?
                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                .Reverse();

            if (parts?.Any() == true)
            {
                // find the first node ID with domains assigned
                foreach (var part in parts)
                {
                    if (int.TryParse(part, out var id) && cultures?.TryGetValue(id, out var allowedCultures) == true)
                    {
                        return allowedCultures;
                    }
                }
            }

            return [];
        }
    }
}