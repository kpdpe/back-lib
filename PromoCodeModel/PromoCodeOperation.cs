using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Journal.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.PromoCode.Model
{
    public class PromoCodeOperation : BaseLambdaClass
    {
        private static void ValidateBenefitDefinition(string ownerID, DataModel.Model.PromoCode promo)
        {
            PromoCodeBenefitRules.Validate(promo.CodeAttributes);
            if (PromoCodeBenefitRules.IsBenefit(promo.CodeAttributes) && ownerID != AppConfigSettings.MASTER_ACCOUNT_ID)
                throw ResponseStatusFactory.BadRequest("Only platform-owned promos may discount platform fees.");
            foreach (var group in promo.CategoryGroups ?? new List<PromoCodeCategoryGroup>())
                PromoCodeBenefitRules.RejectTransactionDiscount(group.CodeAttributes);
        }

        public static void RejectBenefitAsTransactionPromo(DataModel.Model.PromoCode promo)
        {
            PromoCodeBenefitRules.RejectTransactionDiscount(promo.CodeAttributes);
            foreach (var group in promo.CategoryGroups ?? new List<PromoCodeCategoryGroup>())
                PromoCodeBenefitRules.RejectTransactionDiscount(group.CodeAttributes);
        }

        public static DataModel.Model.PromoCode PromoCodeFromDb(PromoCodeDb dbPromoCode, ILambdaContext context)
        {
            DataModel.Model.PromoCode code = null;

            if (FormatValue.NotNull(dbPromoCode))
            {
                code = new DataModel.Model.PromoCode()
                {
                    CreateDate = dbPromoCode.CreateDate,
                    Description = dbPromoCode.Description,
                    EndDate = dbPromoCode.EndDate,
                    Code = dbPromoCode.Code,
                    OrganizationID = dbPromoCode.OrganizationID,
                    PromoCodeID = dbPromoCode.PromoCodeID,
                    Runway = dbPromoCode.Runway,
                    StartDate = dbPromoCode.StartDate,
                    StatusState = dbPromoCode.StatusState,
                    UsageLimit = dbPromoCode.UsageLimit,
                    UsageRemaining = dbPromoCode.UsageRemaining,
                    UsageType = dbPromoCode.UsageType,
                    CodeAttributes = dbPromoCode.CodeAttributes,
                    Category = dbPromoCode.Category,
                    CategoryItems = dbPromoCode.CategoryItems,
                    CategoryGroups = dbPromoCode.CategoryGroups,
                    Type = dbPromoCode.Type,
                };
            }

            return code;
        }

        public static decimal GetPromoDiscountAmount(List<AppliedPromoCode> appliedPromoCodes, ILambdaContext context)
        {
            decimal discountAmount = 0;

            if (FormatValue.NotNull(appliedPromoCodes))
            {
                foreach (AppliedPromoCode appliedPromo in appliedPromoCodes)
                {
                    discountAmount += appliedPromo.DiscountAmount;
                }
            }

            return discountAmount;
        }

        public static async Task<List<DataModel.Model.PromoCode>> GetPromoCodesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.PromoCode> codes = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        codes = MemcachedStore.Get<List<DataModel.Model.PromoCode>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_PROMO_CODES_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(codes) || codes.Count == 0)
                    {
                        codes = new List<DataModel.Model.PromoCode>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "PromoCode",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<PromoCodeDb> promoCodeDbs = DbCRUD<PromoCodeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(promoCodeDbs))
                        {
                            await foreach (PromoCodeDb promoCodeDb in promoCodeDbs)
                            {
                                codes.Add(PromoCodeFromDb(promoCodeDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(codes))
                                {
                                    if (codes.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<DataModel.Model.PromoCode>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_PROMO_CODES_FORMAT_KEY, organizationID), codes, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::GetPromoCodes", ex, context);
                throw;
            }

            return codes;
        }

        // within an org
        public static async Task<List<DataModel.Model.PromoCode>> GetPromoCodesAsync(string organizationID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.PromoCode> statusPromoCodes = new List<DataModel.Model.PromoCode>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<DataModel.Model.PromoCode> codes = await GetPromoCodesAsync(organizationID, context, useCache);
                    if (FormatValue.NotNull(codes))
                    {
                        foreach (DataModel.Model.PromoCode code in codes)
                        {
                            if (FormatValue.IsEqual(code.StatusState, statusState))
                            {
                                statusPromoCodes.Add(code);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::GetPromoCodes", ex, context);
                throw;
            }
            return statusPromoCodes;
        }

        public static async Task<DataModel.Model.PromoCode> GetPromoCodeAsync(string organizationID, string promoCodeID, ILambdaContext context, bool useCache = true)
        {
            DataModel.Model.PromoCode code = null;

            var saved = await DbCRUD<PromoCodeDb>.ReadConsistentAsync(promoCodeID, context);
            if (saved != null && FormatValue.IsEqual(saved.OrganizationID, organizationID))
                code = PromoCodeFromDb(saved, context);

            return code;
        }

        // Do not cache an index snapshot immediately after a write: the GSI may lag.
        public static async Task RefreshPromoCodeCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            if (FormatValue.NotEmptyValue(organizationID))
                await MemcachedStore.DeleteAsync(MemcachedStore.GetCacheKey(
                    MemcachedStore.ORGANIZATION_PROMO_CODES_FORMAT_KEY, organizationID), context);
        }

        public static async Task<string> CreatePromoCodeAsync(string organizationID, DataModel.Model.PromoCode promoCode, ILambdaContext context)
        {
            string codeID = "";
            try
            {
                if (FormatValue.NotNull(promoCode))
                {
                    if (await PromoCodeExistsAsync(organizationID, promoCode.Code, context))
                    {
                        throw ResponseStatusFactory.Conflict("Promo code already exist!");
                    }
                    else
                    {
                        ValidateBenefitDefinition(organizationID, promoCode);
                        codeID = FormatValue.NewID();
                        var dbPromoCode = new PromoCodeDb
                        {
                            OrganizationID = organizationID,
                            Description = promoCode.Description,
                            EndDate = promoCode.EndDate,
                            Code = promoCode.Code,
                            CodeAttributes = promoCode.CodeAttributes,
                            PromoCodeID = codeID,
                            UsageType = promoCode.UsageType,
                            StartDate = promoCode.StartDate,
                            StatusState = promoCode.StatusState,
                            UsageLimit = promoCode.UsageLimit,
                            UsageRemaining = promoCode.UsageLimit,
                            Runway = GetAlias(context),
                            Category = promoCode.Category,
                            CategoryItems = promoCode.CategoryItems,
                            CategoryGroups = promoCode.CategoryGroups,
                            Type = promoCode.Type
                        };

                        await DbCRUD<PromoCodeDb>.CreateAsync(dbPromoCode, context);
                        await RefreshPromoCodeCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::CreatePromoCode", ex, context);
                throw;
            }

            return codeID;
        }

        public static async Task UpdatePromoCodeAsync(string organizationID, string promoCodeID, DataModel.Model.PromoCode promoCode, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(promoCodeID))
                {
                    // does the default store exists?
                    PromoCodeDb dbPromoCode = await DbCRUD<PromoCodeDb>.ReadAsync(promoCodeID, context);
                    if (FormatValue.NotNull(dbPromoCode))
                    {
                        string runway = GetAlias(context);

                        // Validate effective attributes when an update omits them.
                        promoCode.CodeAttributes ??= dbPromoCode.CodeAttributes;
                        ValidateBenefitDefinition(dbPromoCode.OrganizationID, promoCode);

                        await DbCRUD<PromoCodeDb>.UpdateAsync(promoCodeID, context, put: () =>
                            new PromoCodeDb
                            {
                                StartDate = FormatValue.NotNull(promoCode.StartDate) ? promoCode.StartDate : dbPromoCode.StartDate,
                                EndDate = promoCode.EndDate != dbPromoCode.EndDate ? promoCode.EndDate : dbPromoCode.EndDate,
                                Description = FormatValue.NotEmptyValue(promoCode.Description) ? promoCode.Description : dbPromoCode.Description,
                                Code = FormatValue.NotEmptyValue(promoCode.Code) ? promoCode.Code : dbPromoCode.Code,
                                StatusState = FormatValue.NotEmptyValue(promoCode.StatusState) ? promoCode.StatusState : dbPromoCode.StatusState,
                                UsageLimit = promoCode.UsageLimit != 0 ? promoCode.UsageLimit : dbPromoCode.UsageLimit,
                                UsageType = FormatValue.NotEmptyValue(promoCode.UsageType) ? promoCode.UsageType : dbPromoCode.UsageType,
                                Type = FormatValue.NotEmptyValue(promoCode.Type) ? promoCode.Type : dbPromoCode.Type,
                                LastUpdate = DefaultValue.UtcNow(),
                                Category = FormatValue.NotEmptyValue(promoCode.Category) ? promoCode.Category : dbPromoCode.Category,
                                CategoryItems = FormatValue.NotNull(promoCode.CategoryItems) ? promoCode.CategoryItems : dbPromoCode.CategoryItems,
                                CategoryGroups = FormatValue.NotNull(promoCode.CategoryGroups) ? promoCode.CategoryGroups : dbPromoCode.CategoryGroups,
                                CodeAttributes = FormatValue.NotNull(promoCode.CodeAttributes) ? promoCode.CodeAttributes : dbPromoCode.CodeAttributes,
                                Runway = runway
                            });

                        await RefreshPromoCodeCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::UpdatePromoCode", ex, context);
                throw;
            }
        }

        public static async Task RemovePromoCodeAsync(string organizationID, string promoCodeID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(promoCodeID))
                {
                    PromoCodeDb dbPromoCode = await DbCRUD<PromoCodeDb>.ReadAsync(promoCodeID, context);
                    if (FormatValue.NotNull(dbPromoCode))
                    {
                        await DbCRUD<PromoCodeDb>.DeleteAsync(promoCodeID, context);
                        await RefreshPromoCodeCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::RemovePromoCode", ex, context);
                throw;
            }
        }

        public static async Task<bool> PromoCodeExistsAsync(string organizationID, string code, ILambdaContext context)
        {
            List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
            DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
            return FormatValue.NotNull(promoCode);
        }

        public static async Task CheckPromoCodeAsync(string organizationID, string code, ILambdaContext context)
        {
            if (await PromoCodeExistsAsync(organizationID, code, context))
            {
                List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
                if (FormatValue.NotNull(promoCodes))
                {
                    DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                    if (FormatValue.NotNull(promoCode))
                    {
                        RejectBenefitAsTransactionPromo(promoCode);
                        // active code
                        if ((StatusStateType.StringToStatus(promoCode.StatusState) == StatusStateType.Type.Active) ||
                            (StatusStateType.StringToStatus(promoCode.StatusState) == StatusStateType.Type.Unused))
                        {
                            // exceeded usage
                            switch (PromoCodeUsageType.StringToType(promoCode.UsageType))
                            {
                                case PromoCodeUsageType.Type.MultipleUseLimit:
                                    if (promoCode.UsageRemaining == 0)
                                    {
                                        throw ResponseStatusFactory.Forbidden($"Promo code {code} exceeded usage limit!");
                                    }
                                    break;

                                case PromoCodeUsageType.Type.TimeBox:
                                    if (FormatValue.NotNull(promoCode.EndDate))
                                    {
                                        if (DateTime.UtcNow > promoCode.EndDate)
                                        {
                                            await DbCRUD<PromoCodeDb>.UpdateAsync(promoCode.PromoCodeID, context, put: () =>
                                                new PromoCodeDb
                                                {
                                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Expired),
                                                    LastUpdate = DefaultValue.UtcNow()
                                                });

                                            await RefreshPromoCodeCacheAsync(organizationID, context, false);

                                            // update status state to expired 
                                            throw ResponseStatusFactory.BadRequest($"Promo code {code} is expired!");
                                        }
                                    }
                                    break;

                                default: break;
                            }
                        }
                        else
                        {
                            throw ResponseStatusFactory.BadRequest($"Promo code - {code} is no longer available!");
                        }
                    }
                    else
                    {
                        // invalid promo code 
                        throw ResponseStatusFactory.BadRequest($"Invalid promo code - {code} encountered!");
                    }
                }
            }
            else
            {
                // invalid promo code 
                throw ResponseStatusFactory.BadRequest($"Invalid promo code - {code} encountered!");
            }
        }

        public static async Task ApplyPromoCodeAsync(string organizationID, string code, ILambdaContext context)
        {
            if (await PromoCodeExistsAsync(organizationID, code, context))
            {
                List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
                if (FormatValue.NotNull(promoCodes))
                {
                    DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                    if (FormatValue.NotNull(promoCode))
                    {
                        RejectBenefitAsTransactionPromo(promoCode);
                        // active code
                        if (StatusStateType.StringToStatus(promoCode.StatusState) == StatusStateType.Type.Active)
                        {
                            // exceeded usage
                            switch (PromoCodeUsageType.StringToType(promoCode.UsageType))
                            {
                                case PromoCodeUsageType.Type.SingleUse:
                                    await DbCRUD<PromoCodeDb>.UpdateAsync(promoCode.PromoCodeID, context, put: () =>
                                        new PromoCodeDb
                                        {
                                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Claimed),
                                            LastUpdate = DefaultValue.UtcNow()
                                        });

                                    await RefreshPromoCodeCacheAsync(organizationID, context, false);
                                    break;

                                case PromoCodeUsageType.Type.MultipleUseLimit:
                                    if (promoCode.UsageRemaining > 0)
                                    {
                                        // deduct remaining count -- assuming limit=remaining to start
                                        await DbCRUD<PromoCodeDb>.UpdateAsync(promoCode.PromoCodeID, context, put: () =>
                                            new PromoCodeDb
                                            {
                                                UsageRemaining = promoCode.UsageRemaining - 1,
                                                LastUpdate = DefaultValue.UtcNow()
                                            });

                                        await RefreshPromoCodeCacheAsync(organizationID, context, false);
                                    }
                                    break;

                                default: break;
                            }
                        }
                    }
                }
            }
        }

        public static async Task<ComputeDiscountResponse> GetPromoCodeDiscountAsync(string code, List<CategoryItem> categoryItems, ILambdaContext context)
        {
            ComputeDiscountResponse computeResonse = null;

            if (FormatValue.NotEmptyValue(code))
            {
                computeResonse = await GetPromoCodeDiscountAsync(AppConfigSettings.MASTER_ACCOUNT_ID, code, categoryItems, context);
            }

            return computeResonse;
        }

        public static async Task<SubscriptionPromoCode> GetSubscriptionPromoCodeAsync(string code, ILambdaContext context)
        {
            SubscriptionPromoCode subPromoCode = null;

            List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context);
            if (FormatValue.NotNull(promoCodes))
            {
                DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                if (FormatValue.NotNull(promoCode))
                {
                    subPromoCode = new SubscriptionPromoCode()
                    {
                        Code = promoCode.Code,
                        CodeAttributes = promoCode.CodeAttributes,
                        PromoCodeID = promoCode.PromoCodeID
                    };
                }
            }

            return subPromoCode;
        }

        public static async Task<decimal> GetSubscriptionDiscountAsync(string organizationID, decimal amount, string promoCode, ILambdaContext context)
        {
            decimal discountAmount = 0;

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(organizationID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                // account for promo discount 
                SubscriptionPromoCode subPromoCode = dbAccount.SubscriptionPromoCode;
                if (FormatValue.IsNull(subPromoCode))
                {
                    if (FormatValue.NotEmptyValue(promoCode))
                    {
                        subPromoCode = await GetSubscriptionPromoCodeAsync(promoCode, context);
                    }
                }

                if (FormatValue.NotNull(subPromoCode))
                {
                    if ((StatusStateType.StringToStatus(subPromoCode.StatusState) == StatusStateType.Type.Unused) ||
                       (StatusStateType.StringToStatus(subPromoCode.StatusState) == StatusStateType.Type.Active))
                    {
                        // compute discount amount 
                        discountAmount = await GetPromoCodeDiscountAsync(organizationID, promoCode, amount, context);
                    }
                }
            }

            return discountAmount;
        }

        public static async Task<decimal> GetPromoCodeDiscountAsync(string organizationID, string code, decimal originalPrice, ILambdaContext context)
        {
            decimal discountAmount = 0;

            if (FormatValue.NotEmptyValue(code))
            {
                // promo code provided - look up attribute.  
                List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
                if (FormatValue.NotNull(promoCodes))
                {
                    DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                    if (FormatValue.NotNull(promoCode))
                    {
                        RejectBenefitAsTransactionPromo(promoCode);
                        string promoCodeType = "";

                        if (FormatValue.NotNull(promoCode.CodeAttributes))
                        {
                            // found the promo code - compute discount value.
                            PromoCodeAttributes attributes = promoCode.CodeAttributes;
                            if (FormatValue.NotNull(attributes))
                            {
                                // apply fixed amount discount
                                if (attributes.FixedAmountDiscount > 0)
                                {
                                    discountAmount = attributes.FixedAmountDiscount;
                                    promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.FixedAmountDiscount);
                                }

                                // apply percent amount -- allow for fixed plus percent
                                if (attributes.PercentDiscount > 0)
                                {
                                    decimal percentAmount = ((decimal)attributes.PercentDiscount / 100M) * originalPrice;
                                    discountAmount = percentAmount;
                                    promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);
                                }
                            }
                        }
                        else if (FormatValue.NotNull(promoCode.CategoryGroups) && promoCode.CategoryGroups.Count > 0)
                        {
                            foreach (var categoryGroup in promoCode.CategoryGroups)
                            {
                                PromoCodeAttributes attributes = categoryGroup.CodeAttributes;

                                if (FormatValue.NotNull(attributes))
                                {
                                    decimal tempDiscount = 0;

                                    if (attributes.FixedAmountDiscount > 0)
                                    {
                                        tempDiscount = attributes.FixedAmountDiscount;
                                        promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.FixedAmountDiscount);
                                    }

                                    if (attributes.PercentDiscount > 0)
                                    {
                                        decimal percentAmount = ((decimal)attributes.PercentDiscount / 100M) * originalPrice;
                                        tempDiscount = percentAmount;
                                        promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);
                                    }

                                    // Apply highest discount among multiple category sets
                                    if (tempDiscount > discountAmount)
                                        discountAmount = tempDiscount;
                                }
                            }
                        }
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"Invalid promo code!  There is no promo code that matches {code}.");
                    }
                }
            }

            return discountAmount;
        }

        public static async Task<ComputeDiscountResponse> GetPromoCodeDiscountAsync(string organizationID, string code, List<CategoryItem> categoryItems, ILambdaContext context)
        {
            ComputeDiscountResponse computeResponse = null;
            if (FormatValue.NotEmptyValue(code))
            {
                // promo code provided - look up attribute.  
                List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
                if (FormatValue.NotNull(promoCodes))
                {
                    DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                    if (FormatValue.NotNull(promoCode))
                    {
                        string promoCodeType = "";
                        RejectBenefitAsTransactionPromo(promoCode);
                        decimal totalDiscountAmount = 0;
                        List<DiscountCategoryItem> discountCategoryItems = new List<DiscountCategoryItem>();
                        if (FormatValue.NotNull(promoCode.CategoryGroups) && promoCode.CategoryGroups.Count > 0)
                        {
                            foreach (var categoryGroup in promoCode.CategoryGroups)
                            {
                                PromoCodeAttributes attributes = categoryGroup.CodeAttributes ?? promoCode.CodeAttributes;

                                foreach (CategoryItem categoryItem in categoryItems)
                                {
                                    PromoCodeCategoryItem match = null;

                                    if (FormatValue.NotEmptyValue(categoryItem.SubCategoryID))
                                    {
                                        match = categoryGroup.CategoryItems.Find(ci => FormatValue.IsEqual(ci.CategoryID, categoryItem.SubCategoryID));
                                    }
                                    else
                                    {
                                        match = categoryGroup.CategoryItems.Find(ci => FormatValue.IsEqual(ci.CategoryID, categoryItem.CategoryID));
                                    }

                                    if (FormatValue.NotNull(match))
                                    {
                                        decimal discountAmount = 0;

                                        if (attributes.FixedAmountDiscount > 0)
                                        {
                                            discountAmount = attributes.FixedAmountDiscount;
                                            promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.FixedAmountDiscount);
                                        }

                                        if (attributes.PercentDiscount > 0)
                                        {
                                            decimal percentAmount = ((decimal)attributes.PercentDiscount / 100M) * categoryItem.Price;
                                            discountAmount = percentAmount;
                                            promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);
                                        }

                                        discountCategoryItems.Add(new DiscountCategoryItem()
                                        {
                                            CategoryID = categoryItem.CategoryID,
                                            SubCategoryID = categoryItem.SubCategoryID,
                                            Price = categoryItem.Price,
                                            DiscountPrice = categoryItem.Price - discountAmount,
                                            DiscountAmount = discountAmount * categoryItem.Quantity,
                                            Quantity = categoryItem.Quantity
                                        });

                                        totalDiscountAmount += (discountAmount * categoryItem.Quantity);
                                    }
                                }
                            }
                        }
                        // 🟣 Single-category promo
                        else
                        {
                            PromoCodeAttributes attributes = promoCode.CodeAttributes;
                            if (FormatValue.NotNull(attributes))
                            {
                                foreach (CategoryItem categoryItem in categoryItems)
                                {
                                    PromoCodeCategoryItem match = null;
                                    if (FormatValue.NotEmptyValue(categoryItem.SubCategoryID))
                                    {
                                        match = promoCode.CategoryItems.Find(ci => FormatValue.IsEqual(ci.CategoryID, categoryItem.SubCategoryID));
                                    }

                                    if (FormatValue.IsNull(match) && FormatValue.NotEmptyValue(categoryItem.CategoryID))
                                    {
                                        match = promoCode.CategoryItems.Find(ci => FormatValue.IsEqual(ci.CategoryID, categoryItem.CategoryID));
                                    }

                                    if (FormatValue.NotNull(match))
                                    {
                                        decimal discountAmount = 0;

                                        if (attributes.FixedAmountDiscount > 0)
                                        {
                                            discountAmount = attributes.FixedAmountDiscount;
                                            promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.FixedAmountDiscount);
                                        }

                                        if (attributes.PercentDiscount > 0)
                                        {
                                            decimal percentAmount = ((decimal)attributes.PercentDiscount / 100M) * categoryItem.Price;
                                            discountAmount = percentAmount;
                                            promoCodeType = PromoCodeType.TypeToString(PromoCodeType.Type.PercentDiscount);
                                        }

                                        discountCategoryItems.Add(new DiscountCategoryItem()
                                        {
                                            CategoryID = categoryItem.CategoryID,
                                            SubCategoryID = categoryItem.SubCategoryID,
                                            Price = categoryItem.Price,
                                            DiscountPrice = categoryItem.Price - discountAmount,
                                            DiscountAmount = discountAmount * categoryItem.Quantity,
                                            Quantity = categoryItem.Quantity
                                        });

                                        totalDiscountAmount += (discountAmount * categoryItem.Quantity);
                                    }
                                }
                            }
                        }

                        computeResponse = new ComputeDiscountResponse()
                        {
                            Category = promoCode.Category,
                            DiscountAmount = totalDiscountAmount,
                            OrganizationID = promoCode.OrganizationID,
                            PromoDescription = promoCode.Description,
                            PromoCode = promoCode.Code,
                            PromoCodeID = promoCode.PromoCodeID,
                            PromoCodeType = promoCodeType,
                            DiscountCategoryItems = discountCategoryItems
                        };
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"Invalid promo code!  There is no promo code that matches {code}.");
                    }
                }
            }

            return computeResponse;
        }

        public static async Task<ValidateCodeResponse> ValidateCodeAsync(string organizationID, string code, ILambdaContext context)
        {
            ValidateCodeResponse response = null;

            if (FormatValue.NotEmptyValue(code))
            {
                // promo code provided - look up attribute.  
                List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
                if (FormatValue.NotNull(promoCodes))
                {
                    DataModel.Model.PromoCode promoCode = promoCodes.Find(item => FormatValue.IsEqual(item.Code, code));
                    if (FormatValue.NotNull(promoCode))
                    {
                        RejectBenefitAsTransactionPromo(promoCode);
                        decimal fixedAmount = 0;
                        int percentAmount = 0;

                        // Case 1: Single category
                        if (FormatValue.NotNull(promoCode.CodeAttributes))
                        {
                            PromoCodeAttributes attributes = promoCode.CodeAttributes;
                            if (FormatValue.NotNull(attributes))
                            {
                                if (attributes.FixedAmountDiscount > 0)
                                    fixedAmount = attributes.FixedAmountDiscount;

                                if (attributes.PercentDiscount > 0)
                                    percentAmount = attributes.PercentDiscount;
                            }

                            response = new ValidateCodeResponse()
                            {
                                DiscountType = fixedAmount > 0
                                    ? DiscountType.TypeToString(DiscountType.Type.FixedAmount)
                                    : DiscountType.TypeToString(DiscountType.Type.PercentOff),
                                FixedAmountValue = fixedAmount,
                                PercentValue = percentAmount,
                                PromoCode = code,
                                Category = promoCode.Category,
                                CategoryItems = promoCode.CategoryItems,
                                CategoryGroups = null
                            };
                        }
                        // Case 2: Multi category (e.g., event + ticket type)
                        else if (FormatValue.NotNull(promoCode.CategoryGroups) && promoCode.CategoryGroups.Count > 0)
                        {
                            // Combine or show details for multiple categories
                            List<PromoCodeCategoryGroup> categories = promoCode.CategoryGroups;
                            var firstAttr = categories[0].CodeAttributes;

                            if (FormatValue.NotNull(firstAttr))
                            {
                                if (firstAttr.FixedAmountDiscount > 0)
                                    fixedAmount = firstAttr.FixedAmountDiscount;

                                if (firstAttr.PercentDiscount > 0)
                                    percentAmount = firstAttr.PercentDiscount;
                            }

                            response = new ValidateCodeResponse()
                            {
                                DiscountType = fixedAmount > 0
                                    ? DiscountType.TypeToString(DiscountType.Type.FixedAmount)
                                    : DiscountType.TypeToString(DiscountType.Type.PercentOff),
                                FixedAmountValue = fixedAmount,
                                PercentValue = percentAmount,
                                PromoCode = code,
                                Category = null,
                                CategoryItems = null,
                                CategoryGroups = categories // include event + ticket type info
                            };
                        }
                    }
                }
            }

            return response;
        }

        public static decimal GetPromoDiscountAmount(string organizationID, string category, string categoryID, List<AppliedPromoCode> appliedPromoCodes, ILambdaContext context)
        {
            decimal discountAmount = 0;

            if (FormatValue.NotNull(appliedPromoCodes))
            {
                foreach (AppliedPromoCode appliedPromoCode in appliedPromoCodes)
                {
                    // does this applied promo code cover this item?
                    DiscountCategoryItem appliedCategory = appliedPromoCode.DiscountCategoryItems.Find(item => FormatValue.IsEqual(item.CategoryID, categoryID));
                    if (FormatValue.NotNull(appliedCategory))
                    {
                        // it does cover it
                        discountAmount += appliedCategory.DiscountAmount;
                    }
                }
            }

            return discountAmount;
        }

        public static Tuple<string, DiscountCategoryItem> FindDiscountedItem(string categoryID, List<AppliedPromoCode> appliedPromoCodes)
        {
            Tuple<string, DiscountCategoryItem> tplDiscountedItem = null;
            foreach (AppliedPromoCode appliedPromoCode in appliedPromoCodes)
            {
                // see if category item is covered among the discounted items
                DiscountCategoryItem discountedItem = appliedPromoCode.DiscountCategoryItems.Find(item => FormatValue.IsEqual(item.CategoryID, categoryID));

                if (FormatValue.IsNull(discountedItem)) 
                {
                    // check to see if sub-category matches
                    discountedItem = appliedPromoCode.DiscountCategoryItems.Find(item => FormatValue.IsEqual(item.SubCategoryID, categoryID));
                }

                if (FormatValue.NotNull(discountedItem))
                {
                    string promoCode = appliedPromoCode.PromoCode;
                    tplDiscountedItem = new Tuple<string, DiscountCategoryItem>(promoCode, discountedItem);
                    break;
                }
            }

            return tplDiscountedItem;
        }

        public static async Task RemoveCatageoryItemAsync(string organizationID, string category, string categoryID, ILambdaContext context)
        {
            List<DataModel.Model.PromoCode> promoCodes = await GetPromoCodesAsync(organizationID, context);
            if (FormatValue.NotNull(promoCodes))
            {
                foreach (var promoCode in promoCodes)
                {
                    if (FormatValue.IsEqual(promoCode.Category, category))
                    {
                        if (FormatValue.NotNull(promoCode.CategoryItems))
                        {
                            List<PromoCodeCategoryItem> items = promoCode.CategoryItems;
                            PromoCodeCategoryItem item = items.Find(item => FormatValue.IsEqual(item.CategoryID, categoryID));
                            if (FormatValue.NotNull(item))
                            {
                                // remove it
                                items.Remove(item);

                                // update the database
                                PromoCodeDb dbPromoCode = await DbCRUD<PromoCodeDb>.ReadAsync(promoCode.PromoCodeID, context);
                                if (FormatValue.NotNull(dbPromoCode))
                                {
                                    await DbCRUD<PromoCodeDb>.UpdateAsync(promoCode.PromoCodeID, context, put: () =>
                                    new PromoCodeDb
                                    {
                                        CategoryItems = items,
                                        LastUpdate = DefaultValue.UtcNow()

                                    });
                                }
                            }
                        }
                    }
                }

                await RefreshPromoCodeCacheAsync(organizationID, context, false);
            }
        }

        public static async Task ProcessPromoDiscountAmountAsync(string transactionID, string accountID, List<AppliedPromoCode> promoCodes, ILambdaContext context)
        {
            // keep track of individual subscription payment that makes up the credit balance
            try
            {
                // add all applied discounts
                decimal amount = 0;
                foreach(AppliedPromoCode promoCode in promoCodes)
                {
                    foreach (DiscountCategoryItem item in promoCode.DiscountCategoryItems)
                    {
                        amount += item.DiscountAmount;
                    }
                }

                RecordTransactionRequest recordRequest = new RecordTransactionRequest()
                {
                    Amount = amount,
                    EntryType = EntryType.TypeToString(EntryType.Type.Credit),
                    Notes = $"Promo discount for account - {accountID}.",
                    PayeeAccountID = accountID,
                    PayerAccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                    PaymentMethod = PaymentMethods.MethodToString(PaymentMethods.Method.Discount),
                    PaymentSource = AppConfigSettings.MASTER_ACCOUNT_ID,
                    ReferenceID = FormatValue.NotNull(promoCodes) ? JsonConvert.SerializeObject(promoCodes) : "",
                    TransactionID = $"{transactionID}-{accountID}",
                    TransactionType = TransactionType.TypeToString(TransactionType.Type.PromoDiscount),
                    TransactionTypeID = AppConfigSettings.MASTER_ACCOUNT_ID,
                    PayerEmail = "support@gogiveanywhere.com",
                    FeeType = "",
                    Status = TransactionStatus.StatusToString(TransactionStatus.Status.Discounted)
                };

                await JournalOperation.RecordTransactionAsync(recordRequest, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::RecordPromoDiscountAmount", ex, context);
                throw;
            }
        }

        public static async Task<List<AppliedPromoCode>> GetAppliedPromoCodesAsync(string transactionType, string transactionID, ILambdaContext context)
        {
            List<AppliedPromoCode> appliedPromoCodes = new List<AppliedPromoCode>();
            try
            {
                switch(TransactionType.StringToType(transactionType))
                {
                    case TransactionType.Type.Store:
                        {
                            StoreFrontOrderDb dbOrder = await DbCRUD<StoreFrontOrderDb>.ReadAsync(transactionID, context);
                            if (FormatValue.NotNull(dbOrder))
                            {
                                // get the applied promo codes
                                if (FormatValue.NotNull(dbOrder.AppliedPromoCodes))
                                {
                                    appliedPromoCodes = dbOrder.AppliedPromoCodes;
                                }
                            }
                        }
                        break;
                    case TransactionType.Type.Ticket:
                        {
                            TicketOrderDb dbOrder = await DbCRUD<TicketOrderDb>.ReadAsync(transactionID, context);
                            if (FormatValue.NotNull(dbOrder))
                            {
                                // get the applied promo codes
                                if (FormatValue.NotNull(dbOrder.AppliedPromoCodes))
                                {
                                    appliedPromoCodes = dbOrder.AppliedPromoCodes;
                                }
                            }
                        }
                        break;
                    case TransactionType.Type.Raffle:
                        {
                            RaffleTicketOrderDb dbOrder = await DbCRUD<RaffleTicketOrderDb>.ReadAsync(transactionID, context);
                            if (FormatValue.NotNull(dbOrder))
                            {
                                // get the applied promo codes
                                if (FormatValue.NotNull(dbOrder.AppliedPromoCodes))
                                {
                                    appliedPromoCodes = dbOrder.AppliedPromoCodes;
                                }
                            }
                        }
                        break;
                    case TransactionType.Type.Class:
                        {
                            SignupOrderDb dbOrder = await DbCRUD<SignupOrderDb>.ReadAsync(transactionID, context);
                            if (FormatValue.NotNull(dbOrder))
                            {
                                // get the applied promo codes
                                if (FormatValue.NotNull(dbOrder.AppliedPromoCodes))
                                {
                                    appliedPromoCodes = dbOrder.AppliedPromoCodes;
                                }
                            }
                        }
                        break;
                    case TransactionType.Type.Subscription:
                        {
                            // get the transaction
                            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(transactionID, context);
                            if (FormatValue.NotNull(dbAccount))
                            {
                                SubscriptionPromoCode promoCode = dbAccount.SubscriptionPromoCode;
                                if (FormatValue.NotNull(promoCode))
                                {
                                    AppliedPromoCode appliedPromoCode = new AppliedPromoCode()
                                    {
                                        PromoCode = promoCode.Code,
                                        DiscountAmount  = promoCode.DiscountClaimed,
                                    };
                                }
                            }
                        }
                        break;
                    case TransactionType.Type.SubscriptionAddOn:

                        // no promo code 
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("PromoCodeOperation::GetAppliedPromoCodesAsync", ex, context);
                throw;
            }
            return appliedPromoCodes;
        }
    }
}
