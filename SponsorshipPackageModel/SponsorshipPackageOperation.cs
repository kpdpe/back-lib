using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.SponsorshipPackage.Model
{
    public class SponsorshipPackageOperation : BaseLambdaClass
    {
        public static async Task<List<DataModel.Model.SponsorshipPackage>>
            GetSponsorshipPackagesByIDAsync(
                string organizationID,
                string eventID,
                ILambdaContext context,
                bool useCache = true)
        {
            List<DataModel.Model.SponsorshipPackage> sponsorshipPackages = new();

            try
            {
                if (FormatValue.EmptyValue(organizationID))
                {
                    throw ResponseStatusFactory.BadRequest(
                        "OrganizationID cannot be empty!");
                }

                List<DataModel.Model.SponsorshipPackage> allPackages =
                    await GetSponsorshipPackagesAsync(
                        organizationID,
                        context,
                        useCache);

                if (FormatValue.IsNull(allPackages))
                {
                    return sponsorshipPackages;
                }

                if (FormatValue.NotEmptyValue(eventID))
                {
                    // Return sponsorship packages for this event only.
                    foreach (
                        DataModel.Model.SponsorshipPackage sponsorshipPackage
                        in allPackages)
                    {
                        if (FormatValue.NotNull(sponsorshipPackage) &&
                            FormatValue.IsEqual(
                                sponsorshipPackage.EventID,
                                eventID))
                        {
                            sponsorshipPackages.Add(
                                sponsorshipPackage);
                        }
                    }
                }
                else
                {
                    // Return all sponsorship packages for the organization.
                    sponsorshipPackages = allPackages;
                }
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    $"SponsorshipPackageOperation::GetSponsorshipPackagesByIDAsync",
                    ex,
                    context);

                throw;
            }

            return sponsorshipPackages;
        }

        public static async Task<List<DataModel.Model.SponsorshipPackage>> GetSponsorshipPackagesByTypeAsync(string organizationID, string eventType, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.SponsorshipPackage> sponsorshipPackages = new();
            try
            {
                if (FormatValue.EmptyValue(organizationID))
                {
                    throw ResponseStatusFactory.BadRequest("OrganizationID cannot be empty!");
                }

                if (FormatValue.NotEmptyValue(eventType))
                {
                    List<DataModel.Model.SponsorshipPackage> allPackages =
                        await GetSponsorshipPackagesAsync(
                            organizationID,
                            context,
                            useCache);

                    string normalizedEventType =
                        NormalizeEventType(eventType);

                    sponsorshipPackages = allPackages
                        .Where(package =>
                            string.Equals(
                                NormalizeEventType(package.EventType),
                                normalizedEventType,
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    // return all ticket types for the organization
                    sponsorshipPackages = await GetSponsorshipPackagesAsync(organizationID, context, useCache);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SponsorshipPackageOperation::GetSponsorshipPackagesByTypeAsync", ex, context);
                throw;
            }


            return sponsorshipPackages;
        }

        private static string NormalizeEventType(string eventType)
        {
            return (eventType ?? DefaultValue.EMPTY_STRING)
                .Trim()
                .Replace('_', '-')
                .ToLowerInvariant();
        }


        public static async Task<DataModel.Model.SponsorshipPackage> GetSponsorshipPackageAsync(string organizationID, string eventID, string SponsorshipPackageID, ILambdaContext context, bool useCache = true)
        {
            DataModel.Model.SponsorshipPackage SponsorshipPackage = null;
            try
            {
                List<DataModel.Model.SponsorshipPackage> SponsorshipPackages = await GetSponsorshipPackagesByIDAsync(organizationID, eventID, context, useCache);
                if (FormatValue.NotNull(SponsorshipPackages))
                {
                    SponsorshipPackage = SponsorshipPackages.Find(item => FormatValue.IsEqual(item.SponsorshipPackageID, SponsorshipPackageID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SponsorshipPackageOperation::GetSponsorshipPackagesAsync", ex, context);
                throw;
            }


            return SponsorshipPackage;
        }

        public static async Task<List<DataModel.Model.SponsorshipPackage>>
            GetSponsorshipPackagesAsync(
                string organizationID,
                ILambdaContext context,
                bool useCache = true)
        {
            try
            {
                if (!FormatValue.NotEmptyValue(organizationID))
                {
                    return new List<DataModel.Model.SponsorshipPackage>();
                }

                string cacheKey =
                    MemcachedStore.GetCacheKey(
                        MemcachedStore.ORGANIZATION_EVENT_SPONSORSHIP_PACKAGES_FORMAT_KEY,
                        organizationID);

                /*
                 * Never work directly against a mutable List<T>
                 * returned from cache.
                 */
                if (useCache)
                {
                    List<DataModel.Model.SponsorshipPackage> cachedPackages =
                        MemcachedStore.Get<List<DataModel.Model.SponsorshipPackage>>(
                            cacheKey,
                            context);

                    if (FormatValue.NotNull(cachedPackages))
                    {
                        /*
                         * Return our own snapshot rather than the
                         * cache's mutable List<T> instance.
                         */
                        return await ReadCurrentPackagesAsync(organizationID, cachedPackages, context);
                    }
                }

                List<DataModel.Model.SponsorshipPackage> packages =
                    new List<DataModel.Model.SponsorshipPackage>();

                Dictionary<string, AttributeValue> attrValues =
                    new Dictionary<string, AttributeValue>
                    {
                {
                    ":v_AccountID",
                    new AttributeValue(organizationID)
                }
                    };

                QueryRequest request =
                    new QueryRequest
                    {
                        TableName = "SponsorshipPackage",
                        IndexName = "AccountID-index",
                        KeyConditionExpression =
                            "AccountID = :v_AccountID",
                        ExpressionAttributeValues =
                            attrValues
                    };

                IAsyncEnumerable<SponsorshipPackageDb>
                    sponsorshipPackageDbs =
                        DbCRUD<SponsorshipPackageDb>.QueryAsync(
                            request,
                            context);

                if (FormatValue.NotNull(sponsorshipPackageDbs))
                {
                    await foreach (
                        SponsorshipPackageDb sponsorshipPackageDb
                        in sponsorshipPackageDbs)
                    {
                        DataModel.Model.SponsorshipPackage package =
                            SponsorshipPackageFromDb(
                                sponsorshipPackageDb,
                                context);

                        if (FormatValue.NotNull(package))
                        {
                            packages.Add(package);
                        }
                    }
                }

                if (useCache)
                {
                    /*
                     * Give MemcachedStore a snapshot.
                     *
                     * Do not pass the working packages list directly
                     * because it is mutable.
                     */
                    List<DataModel.Model.SponsorshipPackage>
                        cacheSnapshot =
                            packages.ToList();

                    MemcachedStore.AddOrUpdate<
                        List<DataModel.Model.SponsorshipPackage>>(
                            cacheKey,
                            cacheSnapshot,
                            context);
                }

                /*
                 * Return a separate list so callers cannot modify
                 * the same List<T> instance supplied to the cache.
                 */
                return await ReadCurrentPackagesAsync(organizationID, packages, context);
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "SponsorshipPackageOperation::GetSponsorshipPackagesAsync",
                    ex,
                    context);

                throw;
            }
        }


        private static Task<List<DataModel.Model.SponsorshipPackage>> ReadCurrentPackagesAsync(
            string organizationID, List<DataModel.Model.SponsorshipPackage> packages, ILambdaContext context)
        {
            // Reservations change stock outside the metadata cache. Read current records
            // consistently on both cache hits and index misses, without mutating cached objects.
            return SponsorshipPackageAvailability.ReadAsync(organizationID, packages.Select(p => p.SponsorshipPackageID),
                id => DbCRUD<SponsorshipPackageDb>.ReadConsistentAsync(id, context),
                record => SponsorshipPackageFromDb(record, context));
        }

        public static DataModel.Model.SponsorshipPackage SponsorshipPackageFromDb(SponsorshipPackageDb dbPackage, ILambdaContext context)
        {
            DataModel.Model.SponsorshipPackage page = null;

            if (FormatValue.NotNull(dbPackage))
            {
                if (FormatValue.NotEmptyValue(dbPackage.SponsorshipPackageID))
                {
                    page = new DataModel.Model.SponsorshipPackage()
                    {
                        AccountID = dbPackage.AccountID,
                        Available = dbPackage.Available,
                        Benefits = dbPackage.Benefits,
                        CollectContactInfo = dbPackage.CollectContactInfo,
                        CollectLogo = dbPackage.CollectLogo,
                        CollectOrganizationName = dbPackage.CollectOrganizationName,
                        Description = dbPackage.Description,
                        EventID = dbPackage.EventID,
                        SponsorshipPackageID = dbPackage.SponsorshipPackageID,
                        IncludedAdmissions = dbPackage.IncludedAdmissions,
                        IncludedRaffleBundles = SponsorshipRaffleBenefits.Read(dbPackage.IncludedRaffleBundlesJson),
                        Name = dbPackage.Name,
                        Label = dbPackage.Label,
                        Icon = dbPackage.Icon,
                        Price = dbPackage.Price,
                        QuantityAvailable = dbPackage.QuantityAvailable,
                        QuantityRemaining = dbPackage.QuantityRemaining,
                        RequireAdditionalInfo = dbPackage.RequireAdditionalInfo,
                        DisplayOrder = dbPackage.DisplayOrder,
                        EventType = dbPackage.EventType,
                        SponsorshipPackageType = dbPackage.SponsorshipPackageType,
                    };
                }
            }

            return page;
        }

        public static async Task<bool> SponsorshipPackageExistsAsync(string accountID, string eventID, string name, ILambdaContext context)
        {
            List<DataModel.Model.SponsorshipPackage> SponsorshipPackages = await GetSponsorshipPackagesByIDAsync(accountID, eventID, context);
            DataModel.Model.SponsorshipPackage SponsorshipPackage = SponsorshipPackages.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(SponsorshipPackage);
        }

        public static async Task<string> CreateSponsorshipPackageAsync(string accountID, string eventID, DataModel.Model.SponsorshipPackage sponsorshipPackage, ILambdaContext context, bool refreshEventCache = true)
        {
            string packageID = "";
            try
            {
                if (FormatValue.NotEmptyValue(eventID))
                {
                    if (FormatValue.NotNull(sponsorshipPackage))
                    {
                        if (await SponsorshipPackageExistsAsync(accountID, eventID, sponsorshipPackage.Name, context))
                        {
                            throw ResponseStatusFactory.Conflict($"An event sponsorship package named {sponsorshipPackage.Name} already exist!");
                        }
                        else
                        {
                            var raffleBenefits = await SponsorshipRaffleBenefits.ResolveAsync(sponsorshipPackage.IncludedRaffleBundles, accountID, eventID, context);
                            packageID = FormatValue.NewID();
                            SponsorshipPackageDb dbPackage = new SponsorshipPackageDb()
                            {
                                AccountID = accountID,
                                EventID = eventID,
                                EventType = sponsorshipPackage.EventType,
                                SponsorshipPackageType = sponsorshipPackage.SponsorshipPackageType,
                                SponsorshipPackageID = packageID,
                                Name = sponsorshipPackage.Name,
                                Label = sponsorshipPackage.Label,
                                Icon = sponsorshipPackage.Icon,
                                Description = sponsorshipPackage.Description,
                                Price = sponsorshipPackage.Price,
                                QuantityAvailable = sponsorshipPackage.QuantityAvailable,
                                QuantityRemaining = sponsorshipPackage.QuantityAvailable,
                                IncludedAdmissions = sponsorshipPackage.IncludedAdmissions,
                                IncludedRaffleBundlesJson = raffleBenefits,
                                Benefits = sponsorshipPackage.Benefits,
                                CollectOrganizationName = sponsorshipPackage.CollectOrganizationName,
                                CollectContactInfo = sponsorshipPackage.CollectContactInfo,
                                CollectLogo = sponsorshipPackage.CollectLogo,
                                RequireAdditionalInfo = sponsorshipPackage.RequireAdditionalInfo,
                                Available = sponsorshipPackage.Available,
                                DisplayOrder = sponsorshipPackage.DisplayOrder
                            };

                            await DbCRUD<SponsorshipPackageDb>.CreateAsync(dbPackage, context);
                            await RefreshSponsorshipPackagesCacheAsync(accountID, context, false);
                            if (refreshEventCache && sponsorshipPackage.QuantityAvailable > 0)
                            {
                                await EventOperation.RefreshEventsCacheAsync(accountID, sponsorshipPackage.EventType, context, false);
                            }
                        }
                    }

                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SponsorshipPackageOperation::CreateSponsorshipPackageAsync", ex, context);
                throw;
            }


            return packageID;
        }

        public static async Task UpdateSponsorshipPackageAsync(string accountID, string eventID, string SponsorshipPackageID, DataModel.Model.SponsorshipPackage SponsorshipPackage, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(SponsorshipPackageID))
                {
                    if (FormatValue.NotNull(SponsorshipPackage))
                    {
                        // Verify the package belongs to the requested organization and event.
                        SponsorshipPackageDb dbPackage = await DbCRUD<SponsorshipPackageDb>.ReadAsync(SponsorshipPackageID, context);
                        if (dbPackage == null || !FormatValue.IsEqual(dbPackage.AccountID, accountID) ||
                            !FormatValue.IsEqual(dbPackage.EventID, eventID))
                        {
                            throw ResponseStatusFactory.NotFound("Sponsorship package not found for this account and event.");
                        }
                        if (FormatValue.NotNull(dbPackage))
                        {
                            // adjust number on hand base on max capacity changes
                            long maxCapacityDelta = SponsorshipPackage.QuantityAvailable - dbPackage.QuantityAvailable;

                            long numberOnHand = dbPackage.QuantityRemaining + maxCapacityDelta;
                            if (numberOnHand < 0)
                            {
                                numberOnHand = 0;
                            }

                            var raffleBenefits = await SponsorshipRaffleBenefits.ResolveAsync(SponsorshipPackage.IncludedRaffleBundles ?? SponsorshipRaffleBenefits.Read(dbPackage.IncludedRaffleBundlesJson), accountID, eventID, context);
                            using var purchaseDb = DbCRUD<SponsorshipPackageDb>.DBClient(context);
                            await new SponsorshipPurchaseStore(purchaseDb).UpdatePackageAsync(dbPackage,
                                new SponsorshipPackageDb
                                {
                                    Price = SponsorshipPackage.Price != 0 ? SponsorshipPackage.Price : dbPackage.Price,
                                    SponsorshipPackageType = FormatValue.NotEmptyValue(SponsorshipPackage.SponsorshipPackageType) ? SponsorshipPackage.SponsorshipPackageType : dbPackage.SponsorshipPackageType,
                                    QuantityAvailable = SponsorshipPackage.QuantityAvailable > 0 ? SponsorshipPackage.QuantityAvailable : dbPackage.QuantityAvailable,
                                    QuantityRemaining = SponsorshipPackage.QuantityAvailable > 0 ? numberOnHand : dbPackage.QuantityRemaining,
                                    Available = SponsorshipPackage.Available != dbPackage.Available ? SponsorshipPackage.Available : dbPackage.Available,
                                    RequireAdditionalInfo = SponsorshipPackage.RequireAdditionalInfo != dbPackage.RequireAdditionalInfo ? SponsorshipPackage.RequireAdditionalInfo : dbPackage.RequireAdditionalInfo,
                                    CollectOrganizationName = SponsorshipPackage.CollectOrganizationName != dbPackage.CollectOrganizationName ? SponsorshipPackage.CollectOrganizationName : dbPackage.CollectOrganizationName,
                                    CollectContactInfo = SponsorshipPackage.CollectContactInfo != dbPackage.CollectContactInfo ? SponsorshipPackage.CollectContactInfo : dbPackage.CollectContactInfo,
                                    CollectLogo = SponsorshipPackage.CollectLogo != dbPackage.CollectLogo ? SponsorshipPackage.CollectLogo : dbPackage.CollectLogo,
                                    Name = FormatValue.NotEmptyValue(SponsorshipPackage.Name) ? SponsorshipPackage.Name : dbPackage.Name,
                                    Label = FormatValue.NotEmptyValue(SponsorshipPackage.Label) ? SponsorshipPackage.Label : dbPackage.Label,
                                    Icon = SponsorshipPackage.Icon ?? dbPackage.Icon,
                                    Description = FormatValue.NotEmptyValue(SponsorshipPackage.Description) ? SponsorshipPackage.Description : dbPackage.Description,
                                    IncludedAdmissions = SponsorshipPackage.IncludedAdmissions > 0 ? SponsorshipPackage.IncludedAdmissions : dbPackage.IncludedAdmissions,
                                    IncludedRaffleBundlesJson = raffleBenefits,
                                    Benefits = FormatValue.NotNull(SponsorshipPackage.Benefits) ? SponsorshipPackage.Benefits : dbPackage.Benefits,
                                    DisplayOrder = SponsorshipPackage.DisplayOrder != dbPackage.DisplayOrder ? SponsorshipPackage.DisplayOrder : dbPackage.DisplayOrder,             
                                });

                            
                            await RefreshSponsorshipPackagesCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SponsorshipPackageOperation::UpdateSponsorshipPackageAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveSponsorshipPackageAsync(string accountID, string sponsorshipPackageID, ILambdaContext context)
        {
            try
            {

                if (FormatValue.NotEmptyValue(sponsorshipPackageID))
                {
                    SponsorshipPackageDb dbPackage = await DbCRUD<SponsorshipPackageDb>.ReadAsync(sponsorshipPackageID, context);
                    if (FormatValue.NotNull(dbPackage))
                    {
                        // remove references
                        await DbCRUD<SponsorshipPackageDb>.DeleteAsync(sponsorshipPackageID, context);
                    }
                }

                await RefreshSponsorshipPackagesCacheAsync(accountID, context, false);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SponsorshipPackageOperation::RemoveSponsorshipPackageAsync", ex, context);
                throw;
            }
        }

        public static async Task RefreshSponsorshipPackagesCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<DataModel.Model.SponsorshipPackage> packages = null;

            if (checkCacheExists)
            {
                // update cache
                packages = MemcachedStore.Get<List<DataModel.Model.SponsorshipPackage>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_SPONSORSHIP_PACKAGES_FORMAT_KEY, accountID), context);
            }

            if (FormatValue.NotNull(packages) || (!checkCacheExists))
            {
                // cache exists, refresh it
                packages = await GetSponsorshipPackagesAsync(accountID, context, false);

                if (FormatValue.NotNull(packages))
                {
                    if (packages.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DataModel.Model.SponsorshipPackage>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EVENT_SPONSORSHIP_PACKAGES_FORMAT_KEY, accountID), packages, context);
                    }
                }
            }
        }
    }
}
