using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.ResourceCenter.Model
{
    public class ResourceCenterOperation : BaseLambdaClass
    {
        public static async Task RefreshContentItemsCacheAsync(ILambdaContext context, bool checkCacheExists = true)
        {
            string runway = AWSBaseClass.GetAlias(context);
            List<MarketingContentItem> items = null;
            string cacheKey = MemcachedStore.GetCacheKey(MemcachedStore.RESOURCE_CENTER_CONTENT_ITEMS_FORMAT_KEY, runway);

            if (checkCacheExists)
            {
                items = MemcachedStore.Get<List<MarketingContentItem>>(cacheKey, context);
            }

            if (FormatValue.NotNull(items) || !checkCacheExists)
            {
                items = await LoadContentItemsFromDbAsync(runway, context);
                if (items.Count >= 0)
                {
                    MemcachedStore.AddOrUpdate(cacheKey, items, context);
                }
            }
        }

        public static async Task RefreshTestimonialsCacheAsync(ILambdaContext context, bool checkCacheExists = true)
        {
            string runway = AWSBaseClass.GetAlias(context);
            List<MarketingTestimonial> testimonials = null;
            string cacheKey = MemcachedStore.GetCacheKey(MemcachedStore.RESOURCE_CENTER_TESTIMONIALS_FORMAT_KEY, runway);

            if (checkCacheExists)
            {
                testimonials = MemcachedStore.Get<List<MarketingTestimonial>>(cacheKey, context);
            }

            if (FormatValue.NotNull(testimonials) || !checkCacheExists)
            {
                testimonials = await LoadTestimonialsFromDbAsync(runway, context);
                if (testimonials.Count >= 0)
                {
                    MemcachedStore.AddOrUpdate(cacheKey, testimonials, context);
                }
            }
        }

        public static async Task<List<MarketingContentItem>> GetContentItemsAsync(
            string type,
            string category,
            string tag,
            bool? featured,
            bool includeDrafts,
            ILambdaContext context,
            bool useCache = true,
            string articleType = "",
            string sortBy = "")
        {
            if (!string.IsNullOrWhiteSpace(sortBy) && sortBy != "article_type")
            {
                throw ResponseStatusFactory.BadRequest("sort_by must be article_type or omitted.");
            }
            string runway = AWSBaseClass.GetAlias(context);
            List<MarketingContentItem> allItems = null;
            string cacheKey = MemcachedStore.GetCacheKey(MemcachedStore.RESOURCE_CENTER_CONTENT_ITEMS_FORMAT_KEY, runway);

            if (useCache)
            {
                allItems = MemcachedStore.Get<List<MarketingContentItem>>(cacheKey, context);
            }

            if (FormatValue.IsNull(allItems))
            {
                allItems = await LoadContentItemsFromDbAsync(runway, context);
                if (useCache && FormatValue.NotNull(allItems) && allItems.Count > 0)
                {
                    MemcachedStore.AddOrUpdate(cacheKey, allItems, context);
                }
            }

            foreach (MarketingContentItem item in allItems)
            {
                if (item != null)
                {
                    item.Category = MarketingContentCategories.Normalize(item.Category);
                    item.ArticleType = MarketingArticleTypes.Normalize(item.Type, item.ArticleType);
                }
            }

            return allItems
                .Where(item => ShouldIncludeContent(item, type, category, tag, featured, includeDrafts))
                .Where(item => MarketingArticleTypes.Matches(item.Type, item.ArticleType, articleType))
                .OrderBy(item => sortBy == "article_type" ? item.ArticleType : "", StringComparer.Ordinal)
                .ThenByDescending(item => item.Featured)
                .ThenBy(item => item.SortOrder)
                .ThenByDescending(item => item.PublishedAt ?? item.UpdatedAt)
                .ToList();
        }

        public static async Task<MarketingContentItem> GetContentItemAsync(
            string contentID,
            string slug,
            bool includeDrafts,
            ILambdaContext context)
        {
            MarketingContentItem item = null;
            string normalizedSlug = NormalizeSlug(slug);

            if (FormatValue.NotEmptyValue(contentID))
            {
                item = ContentFromDb(await DbCRUD<MarketingContentItemDb>.ReadAsync(contentID, context));
                if (item != null && item.Runway != AWSBaseClass.GetAlias(context)) item = null;
            }
            else if (FormatValue.NotEmptyValue(normalizedSlug))
            {
                List<MarketingContentItem> allItems = await GetContentItemsAsync(
                    DefaultValue.EMPTY_STRING,
                    DefaultValue.EMPTY_STRING,
                    DefaultValue.EMPTY_STRING,
                    null,
                    includeDrafts,
                    context);

                item = allItems.Find(content => FormatValue.IsEqual(content.Slug, normalizedSlug));
            }

            if (FormatValue.NotNull(item) && !includeDrafts && !FormatValue.IsEqual(item.Status, MarketingPublishStatus.Published))
            {
                item = null;
            }

            return item;
        }

        public static async Task<string> SaveContentItemAsync(MarketingContentItem item, ILambdaContext context)
        {
            if (FormatValue.IsNull(item))
            {
                throw ResponseStatusFactory.BadRequest("Content item is required.");
            }

            if (FormatValue.EmptyValue(item.Title))
            {
                throw ResponseStatusFactory.BadRequest("Content title is required.");
            }

            ResourceContentValidation.Validate(item);
            if (!string.IsNullOrWhiteSpace(item.ContentID))
            {
                var existing = await DbCRUD<MarketingContentItemDb>.ReadAsync(item.ContentID, context);
                if (existing == null || existing.Runway != AWSBaseClass.GetAlias(context))
                    throw ResponseStatusFactory.NotFound("Resource not found.");
                item.CreatedAt = existing.CreatedAt;
                item.PromotionSourceID = existing.PromotionSourceID;
                item.PromotionSourceRevision = existing.PromotionSourceRevision;
            }

            item.HtmlUrl = await ResourceAssetOperation.ResolveUrlAsync(item.HtmlDocumentID, "html", context);
            item.PdfUrl = await ResourceAssetOperation.ResolveUrlAsync(item.PdfDocumentID, "pdf", context);
            item.VideoUrl = string.IsNullOrWhiteSpace(item.VideoDocumentID) ? ResourceVideoOperation.ValidateUrl(item.VideoUrl) : await ResourceVideoOperation.Resolve(item.VideoDocumentID, context);

            if (FormatValue.EmptyValue(item.ContentID))
            {
                item.PromotionSourceID = " ";
                item.PromotionSourceRevision = " ";
                item.ContentID = FormatValue.NewID();
                item.CreatedAt = DefaultValue.UtcNow();
            }

            item.Category = MarketingContentCategories.Normalize(item.Category);
            item.ArticleType = MarketingArticleTypes.Normalize(item.Type, item.ArticleType);
            item.Slug = NormalizeSlug(FormatValue.NotEmptyValue(item.Slug) ? item.Slug : item.Title);
            item.UpdatedAt = DefaultValue.UtcNow();
            item.Runway = AWSBaseClass.GetAlias(context);

            if (FormatValue.IsEqual(item.Status, MarketingPublishStatus.Published) && !item.PublishedAt.HasValue)
            {
                item.PublishedAt = DefaultValue.UtcNow();
            }

            await DbCRUD<MarketingContentItemDb>.PutAsync(ContentToDb(item), context);
            await RefreshContentItemsCacheAsync(context, false);
            return item.ContentID;
        }

        public static async Task RemoveContentItemAsync(string contentID, ILambdaContext context)
        {
            if (FormatValue.EmptyValue(contentID))
            {
                throw ResponseStatusFactory.BadRequest("ContentID is required.");
            }

            MarketingContentItemDb existing = await DbCRUD<MarketingContentItemDb>.ReadAsync(contentID, context);
            if (FormatValue.NotNull(existing))
            {
                if (existing.Runway != AWSBaseClass.GetAlias(context))
                    throw ResponseStatusFactory.NotFound("Resource not found.");
                // Check runway again at deletion time, so a concurrent change cannot
                // cause removal of another environment's content. Archived items qualify too.
                using (var db = new Amazon.DynamoDBv2.AmazonDynamoDBClient())
                {
                    try
                    {
                        await db.DeleteItemAsync(new DeleteItemRequest
                        {
                            TableName = "MarketingContentItem",
                            Key = new Dictionary<string, AttributeValue>
                            {
                                ["ContentID"] = new AttributeValue(contentID)
                            },
                            ConditionExpression = "#runway = :runway",
                            ExpressionAttributeNames = new Dictionary<string, string>
                            {
                                ["#runway"] = "Runway"
                            },
                            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                            {
                                [":runway"] = new AttributeValue(AWSBaseClass.GetAlias(context))
                            }
                        });
                    }
                    catch (ConditionalCheckFailedException)
                    {
                        throw ResponseStatusFactory.NotFound("Resource not found.");
                    }
                }
                await RefreshContentItemsCacheAsync(context, false);
            }
        }

        public static async Task<List<MarketingTestimonial>> GetTestimonialsAsync(bool? featured, bool includeDrafts, ILambdaContext context, bool useCache = true)
        {
            string runway = AWSBaseClass.GetAlias(context);
            List<MarketingTestimonial> allTestimonials = null;
            string cacheKey = MemcachedStore.GetCacheKey(MemcachedStore.RESOURCE_CENTER_TESTIMONIALS_FORMAT_KEY, runway);

            if (useCache)
            {
                allTestimonials = MemcachedStore.Get<List<MarketingTestimonial>>(cacheKey, context);
            }

            if (FormatValue.IsNull(allTestimonials))
            {
                allTestimonials = await LoadTestimonialsFromDbAsync(runway, context);
                if (useCache && FormatValue.NotNull(allTestimonials) && allTestimonials.Count > 0)
                {
                    MemcachedStore.AddOrUpdate(cacheKey, allTestimonials, context);
                }
            }

            return allTestimonials
                .Where(item => (includeDrafts || FormatValue.IsEqual(item.Status, MarketingPublishStatus.Published)) &&
                    (!featured.HasValue || item.Featured == featured.Value))
                .OrderByDescending(item => item.Featured)
                .ThenBy(item => item.SortOrder)
                .ThenByDescending(item => item.UpdatedAt)
                .ToList();
        }

        public static async Task<string> SaveTestimonialAsync(MarketingTestimonial item, ILambdaContext context)
        {
            if (FormatValue.IsNull(item) || FormatValue.EmptyValue(item.Quote))
            {
                throw ResponseStatusFactory.BadRequest("Testimonial quote is required.");
            }

            if (FormatValue.EmptyValue(item.TestimonialID))
            {
                item.TestimonialID = FormatValue.NewID();
                item.CreatedAt = DefaultValue.UtcNow();
            }

            item.UpdatedAt = DefaultValue.UtcNow();
            item.Runway = AWSBaseClass.GetAlias(context);

            await DbCRUD<MarketingTestimonialDb>.PutAsync(TestimonialToDb(item), context);
            await RefreshTestimonialsCacheAsync(context, false);
            return item.TestimonialID;
        }

        private static async Task<List<MarketingContentItem>> LoadContentItemsFromDbAsync(string runway, ILambdaContext context)
        {
            List<MarketingContentItem> items = new List<MarketingContentItem>();

            var request = new QueryRequest
            {
                TableName = "MarketingContentItem",
                IndexName = "Runway-index",
                KeyConditionExpression = "Runway = :v_Runway",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":v_Runway"] = new AttributeValue(runway)
                }
            };

            await foreach (MarketingContentItemDb dbItem in DbCRUD<MarketingContentItemDb>.QueryAsync(request, context))
            {
                MarketingContentItem item = ContentFromDb(dbItem);
                if (FormatValue.NotNull(item))
                {
                    items.Add(item);
                }
            }

            return items;
        }

        private static async Task<List<MarketingTestimonial>> LoadTestimonialsFromDbAsync(string runway, ILambdaContext context)
        {
            List<MarketingTestimonial> testimonials = new List<MarketingTestimonial>();

            var request = new QueryRequest
            {
                TableName = "MarketingTestimonial",
                IndexName = "Runway-index",
                KeyConditionExpression = "Runway = :v_Runway",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":v_Runway"] = new AttributeValue(runway)
                }
            };

            await foreach (MarketingTestimonialDb dbItem in DbCRUD<MarketingTestimonialDb>.QueryAsync(request, context))
            {
                MarketingTestimonial item = TestimonialFromDb(dbItem);
                if (FormatValue.NotNull(item))
                {
                    testimonials.Add(item);
                }
            }

            return testimonials;
        }

        private static bool ShouldIncludeContent(
            MarketingContentItem item,
            string type,
            string category,
            string tag,
            bool? featured,
            bool includeDrafts)
        {
            if (FormatValue.IsNull(item))
            {
                return false;
            }

            if (!includeDrafts && !FormatValue.IsEqual(item.Status, MarketingPublishStatus.Published))
            {
                return false;
            }

            // Management lists retain both channels; public collections expose Website only.
            if (!includeDrafts && !string.IsNullOrWhiteSpace(item.Visibility) && item.Visibility != "website")
            {
                return false;
            }

            if (FormatValue.NotEmptyValue(type) && !FormatValue.IsEqual(item.Type, type) &&
                !(FormatValue.IsEqual(type, MarketingContentType.Article) &&
                  FormatValue.IsEqual(item.Type, MarketingContentType.ExternalArticle)))
            {
                return false;
            }

            if (!MarketingContentCategories.Matches(item.Category, category))
            {
                return false;
            }

            if (featured.HasValue && item.Featured != featured.Value)
            {
                return false;
            }

            if (FormatValue.NotEmptyValue(tag) && !item.Tags.Any(itemTag => FormatValue.IsEqual(itemTag, tag)))
            {
                return false;
            }

            return true;
        }

        private static string NormalizeSlug(string value)
        {
            if (FormatValue.EmptyValue(value))
            {
                return DefaultValue.EMPTY_STRING;
            }

            string slug = value.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9]+", "-");
            return slug.Trim('-');
        }

        private static MarketingContentItem ContentFromDb(MarketingContentItemDb dbItem)
        {
            if (FormatValue.IsNull(dbItem))
            {
                return null;
            }

            return new MarketingContentItem
            {
                ContentID = dbItem.ContentID,
                PromotionSourceID = dbItem.PromotionSourceID,
                PromotionSourceRevision = dbItem.PromotionSourceRevision,
                Slug = dbItem.Slug,
                Type = dbItem.Type,
                Visibility = string.IsNullOrWhiteSpace(dbItem.Visibility) ? "website" : dbItem.Visibility,
                ArticleType = MarketingArticleTypes.Normalize(dbItem.Type, dbItem.ArticleType),
                Category = MarketingContentCategories.Normalize(dbItem.Category),
                Title = dbItem.Title,
                Summary = dbItem.Summary,
                Body = dbItem.Body,
                ExternalUrl = dbItem.ExternalUrl,
                HtmlDocumentID = dbItem.HtmlDocumentID,
                HtmlUrl = dbItem.HtmlUrl,
                PdfDocumentID = dbItem.PdfDocumentID,
                PdfUrl = dbItem.PdfUrl,
                VideoUrl = dbItem.VideoUrl, VideoDocumentID = dbItem.VideoDocumentID, VideoFilename = dbItem.VideoFilename, VideoSizeBytes = dbItem.VideoSizeBytes,
                Author = dbItem.Author,
                HeroImageUrl = dbItem.HeroImageUrl,
                FeaturedImageUrl = dbItem.FeaturedImageUrl,
                Tags = dbItem.Tags ?? new List<string>(),
                RelatedContentIDs = dbItem.RelatedContentIDs ?? new List<string>(),
                SeoTitle = dbItem.SeoTitle,
                MetaDescription = dbItem.MetaDescription,
                CanonicalUrl = dbItem.CanonicalUrl,
                Status = dbItem.Status,
                Featured = dbItem.Featured,
                SortOrder = dbItem.SortOrder,
                PublishedAt = dbItem.PublishedAt,
                CreatedAt = dbItem.CreatedAt,
                UpdatedAt = dbItem.UpdatedAt,
                Runway = dbItem.Runway
            };
        }

        private static MarketingContentItemDb ContentToDb(MarketingContentItem item) => new MarketingContentItemDb
        {
            ContentID = item.ContentID,
            PromotionSourceID = item.PromotionSourceID,
            PromotionSourceRevision = item.PromotionSourceRevision,
            Slug = item.Slug,
            Type = item.Type,
            Visibility = string.IsNullOrWhiteSpace(item.Visibility) ? "website" : item.Visibility,
            ArticleType = MarketingArticleTypes.Normalize(item.Type, item.ArticleType),
            Category = item.Category,
            Title = item.Title,
            Summary = item.Summary,
            Body = item.Body,
            ExternalUrl = item.ExternalUrl,
            HtmlDocumentID = item.HtmlDocumentID,
            HtmlUrl = item.HtmlUrl,
            PdfDocumentID = item.PdfDocumentID,
            PdfUrl = item.PdfUrl,
                VideoUrl = item.VideoUrl, VideoDocumentID = item.VideoDocumentID, VideoFilename = item.VideoFilename, VideoSizeBytes = item.VideoSizeBytes,
            Author = item.Author,
            HeroImageUrl = item.HeroImageUrl,
            FeaturedImageUrl = item.FeaturedImageUrl,
            Tags = item.Tags ?? new List<string>(),
            RelatedContentIDs = item.RelatedContentIDs ?? new List<string>(),
            SeoTitle = item.SeoTitle,
            MetaDescription = item.MetaDescription,
            CanonicalUrl = item.CanonicalUrl,
            Status = item.Status,
            Featured = item.Featured,
            SortOrder = item.SortOrder,
            PublishedAt = item.PublishedAt,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Runway = item.Runway
        };

        private static MarketingTestimonial TestimonialFromDb(MarketingTestimonialDb dbItem)
        {
            if (FormatValue.IsNull(dbItem))
            {
                return null;
            }

            return new MarketingTestimonial
            {
                TestimonialID = dbItem.TestimonialID,
                Quote = dbItem.Quote,
                PersonName = dbItem.PersonName,
                PersonTitle = dbItem.PersonTitle,
                OrganizationName = dbItem.OrganizationName,
                OrganizationID = dbItem.OrganizationID,
                ImageUrl = dbItem.ImageUrl,
                OutcomeMetric = dbItem.OutcomeMetric,
                CapabilityTags = dbItem.CapabilityTags ?? new List<string>(),
                Status = dbItem.Status,
                Featured = dbItem.Featured,
                SortOrder = dbItem.SortOrder,
                CreatedAt = dbItem.CreatedAt,
                UpdatedAt = dbItem.UpdatedAt,
                Runway = dbItem.Runway
            };
        }

        private static MarketingTestimonialDb TestimonialToDb(MarketingTestimonial item) => new MarketingTestimonialDb
        {
            TestimonialID = item.TestimonialID,
            Quote = item.Quote,
            PersonName = item.PersonName,
            PersonTitle = item.PersonTitle,
            OrganizationName = item.OrganizationName,
            OrganizationID = item.OrganizationID,
            ImageUrl = item.ImageUrl,
            OutcomeMetric = item.OutcomeMetric,
            CapabilityTags = item.CapabilityTags ?? new List<string>(),
            Status = item.Status,
            Featured = item.Featured,
            SortOrder = item.SortOrder,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            Runway = item.Runway
        };

    }
}
