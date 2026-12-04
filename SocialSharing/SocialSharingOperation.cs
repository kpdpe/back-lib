using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.SocialSharing
{
    public class SocialSharingOperation : BaseLambdaClass
    {
        public static SocialAccount SocialAccountFromDb(SocialAccountDb dbItem, ILambdaContext context)
        {
            SocialAccount item = null;

            if (FormatValue.NotNull(dbItem))
            {
                item = new SocialAccount()
                {
                    AccessToken = dbItem.AccessToken,
                    AccountID = dbItem.AccountID,
                    AutoPost = dbItem.AutoPost,
                    CreateDate = dbItem.CreateDate,
                    IsConnected = dbItem.IsConnected,
                    LastUpdate = dbItem.LastUpdate,
                    PlatformType = dbItem.PlatformType,
                    PlatformUserID = dbItem.PlatformUserID,
                    PlatformUserName = dbItem.PlatformUserName,
                    RefreshToken = dbItem.RefreshToken,
                    SocialAccountID = dbItem.SocialAccountID,
                    TokenExpirationDate = dbItem?.TokenExpirationDate
                };
            }

            return item;
        }

        public static async Task<List<SocialAccount>> GetSocialAccountsAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<SocialAccount> socialAccounts = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        socialAccounts = MemcachedStore.Get<List<SocialAccount>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SOCIAL_ACCOUNTS_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(socialAccounts))
                    {
                        socialAccounts = new List<SocialAccount>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "SocialAccount",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<SocialAccountDb> socialAccountDbs = DbCRUD<SocialAccountDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(socialAccountDbs))
                        {
                            await foreach (SocialAccountDb socialAccountDb in socialAccountDbs)
                            {
                                socialAccounts.Add(SocialAccountFromDb(socialAccountDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(socialAccounts))
                                {
                                    if (socialAccounts.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<SocialAccount>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_SOCIAL_ACCOUNTS_FORMAT_KEY, accountID), socialAccounts, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SocialSharingOperation::GetSocialAccounts", ex, context);
                throw;
            }

            return socialAccounts;
        }

        public static async Task<SocialAccount> GetSocialAccountAsync(string accountID, string socialAccountID, ILambdaContext context, bool useCache = true)
        {
            SocialAccount socialAccount = null;

            List<SocialAccount> socialAccounts = await GetSocialAccountsAsync(accountID, context, useCache);
            if (FormatValue.NotNull(socialAccounts))
            {
                socialAccount = socialAccounts.Find(item => FormatValue.IsEqual(item.SocialAccountID, socialAccountID));
            }

            return socialAccount;
        }

        public static async Task UpdateSocialAccountAsync(string accountID, string socialAccountID, SocialAccount socialAccount, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(socialAccountID))
                {
                    // does the default store exists?
                    SocialAccountDb dbSocialAccount = await DbCRUD<SocialAccountDb>.ReadAsync(socialAccountID, context);
                    if (FormatValue.NotNull(dbSocialAccount))
                    {

                        string runway = GetAlias(context);
                        await DbCRUD<SocialAccountDb>.UpdateAsync(socialAccountID, context, put: () =>
                            new SocialAccountDb
                            {
                                AccessToken = FormatValue.NotEmptyValue(socialAccount.AccessToken) ? socialAccount.AccessToken : dbSocialAccount.AccessToken,
                                PlatformUserID = FormatValue.NotEmptyValue(socialAccount.PlatformUserID) ? socialAccount.PlatformUserID : dbSocialAccount.PlatformUserID,
                                PlatformUserName = FormatValue.NotEmptyValue(socialAccount.PlatformUserName) ? socialAccount.PlatformUserName : dbSocialAccount.PlatformUserName,
                                IsConnected = socialAccount.IsConnected != dbSocialAccount.IsConnected ? socialAccount.IsConnected : dbSocialAccount.IsConnected,
                                AutoPost = socialAccount.AutoPost != dbSocialAccount.AutoPost ? socialAccount.AutoPost : dbSocialAccount.AutoPost,
                                RefreshToken = FormatValue.NotEmptyValue(socialAccount.RefreshToken) ? socialAccount.RefreshToken : dbSocialAccount.RefreshToken,
                                TokenExpirationDate = FormatValue.NotNull(socialAccount.TokenExpirationDate) ? socialAccount.TokenExpirationDate : dbSocialAccount.TokenExpirationDate,
                                LastUpdate = DefaultValue.UtcNow()
                            });


                        await RefreshSocialAccountsCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SocialSharingOperation::UpdateSocialAccount", ex, context);
                throw;
            }
        }

        public static async Task RemoveSocialAccountAsync(string accountID, string socialAccountID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(socialAccountID))
                {
                    SocialAccountDb dbSocialAccount = await DbCRUD<SocialAccountDb>.ReadAsync(socialAccountID, context);
                    if (FormatValue.NotNull(dbSocialAccount))
                    {
                        await DbCRUD<CRMEmailAddressDb>.DeleteAsync(socialAccountID, context);
                        await RefreshSocialAccountsCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SocialSharingOperation::RemoveSocialAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task<SocialAccount> SocialAccountExists(string accountID, string socialAccountID, ILambdaContext context)
        {
            SocialAccount socialAccount = null;
            List<SocialAccount> socialAccounts = await GetSocialAccountsAsync(accountID, context);
            if (FormatValue.NotNull(socialAccounts))
            {
                socialAccount = socialAccounts.Find(item => FormatValue.IsEqual(item.SocialAccountID, socialAccountID));
            }
            return socialAccount;
        }

        public static async Task RefreshSocialAccountsCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<SocialAccount> socialAccounts = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    socialAccounts = MemcachedStore.Get<List<SocialAccount>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SOCIAL_ACCOUNTS_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(socialAccounts) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    socialAccounts = await GetSocialAccountsAsync(accountID, context, false);

                    if (socialAccounts.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SocialAccount>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_SOCIAL_ACCOUNTS_FORMAT_KEY, accountID), socialAccounts, context);
                    }
                }
            }
        }
    }
}
