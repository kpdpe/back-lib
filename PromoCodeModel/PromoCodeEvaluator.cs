using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;


namespace ScanPay.PromoCode.Model
{
    public class PromoCodeEvaluator: BasePromoCode
    {
        protected PromoCodeEvaluator()
        {
        }


        public PromoCodeEvaluator(string accountID, string code, ILambdaContext context)
            : base(accountID, code, context)
        {
        }

        public async Task<PromoCodeAttributes> GetCodeAttributesAsync()
        {
            PromoCodeAttributes attributes = null;

            DataModel.Model.PromoCode promoCode = await GetPromoCodeAsync();

            if (FormatValue.NotNull(promoCode))
            {
                attributes = promoCode.CodeAttributes;
            }

            return attributes;
        }

        public async Task<bool> IsValidCodeAsync()
        {
            bool valid = false;

            DataModel.Model.PromoCode promoCode = await GetPromoCodeAsync();
            if (FormatValue.NotNull(promoCode))
            {
                valid = (PromoCodeStatus.StringToStatus(promoCode.StatusState) == PromoCodeStatus.Status.Active);
            }

            return valid;
        }

        public async Task<decimal> ComputeAsync(decimal price)
        {
            decimal amount = 0;

            PromoCodeAttributes attributes = await GetCodeAttributesAsync();
            if (FormatValue.NotNull(attributes))
            {
                PromoCodeBenefitRules.RejectTransactionDiscount(attributes);
                if (attributes.FixedAmountDiscount > 0)
                {
                    amount = attributes.FixedAmountDiscount;
                }
                else if (attributes.PercentDiscount > 0)
                {
                    amount = (attributes.PercentDiscount / 100m) * price;
                }
                else
                {
                    amount = 0;
                }
            }

            return amount;
        }


        public decimal Compute(StoreFrontOrder storeOrder)
        {
            return 0;
        }

        public decimal Compute(TicketOrder ticketOrder)
        {
            return 0;
        }

        public decimal Compute(RaffleTicketOrder raffleOrder)
        {
            return 0;
        }

        protected void ThrowIfNotValid(DataModel.Model.PromoCode promoCode, List<CategoryItem> categoryItems)
        {
            if (StatusStateType.StringToStatus(promoCode.StatusState) == StatusStateType.Type.Inactive)
            {
                throw ResponseStatusFactory.BadRequest("Invalid promo code!");
            }   

            bool valid = false;
            var validIds = new List<string>();

            // Collect all promo IDs (from CategoryItems + CategoryGroups)
            if (FormatValue.NotNull(promoCode.CategoryItems))
            {
                foreach (var item in promoCode.CategoryItems)
                {
                    if (FormatValue.NotNull(item.CategoryID))
                    {
                        validIds.Add(item.CategoryID);
                    }
                }
            }

            if (FormatValue.NotNull(promoCode.CategoryGroups))
            {
                foreach (var group in promoCode.CategoryGroups)
                {
                    if (FormatValue.NotNull(group.CategoryItems))
                    {
                        foreach (var item in group.CategoryItems)
                        {
                            if (FormatValue.NotNull(item.CategoryID))
                            {
                                validIds.Add(item.CategoryID);
                            }
                        }
                    }
                }
            }

            // Loop through each request item and check category/subcategory match
            foreach (var reqItem in categoryItems)
            {
                string categoryId = reqItem.CategoryID;
                string subCategoryId = reqItem.SubCategoryID;

                foreach (var promoId in validIds)
                {
                    if (promoId == categoryId || promoId == subCategoryId)
                    {
                        valid = true;
                        break;
                    }
                }

                if (valid)
                {
                    break;
                }
            }

            // Debug logging (always helpful for AWS)
            Console.WriteLine("[DEBUG] === PromoCode Validation ===");
            Console.WriteLine($"[DEBUG] Promo category: {promoCode.Category}");
            Console.WriteLine($"[DEBUG] Valid Promo IDs: {string.Join(", ", validIds)}");
            Console.WriteLine($"[DEBUG] Request Category IDs: {string.Join(", ", categoryItems.Select(c => c.CategoryID))}");
            Console.WriteLine($"[DEBUG] Request SubCategory IDs: {string.Join(", ", categoryItems.Select(c => c.SubCategoryID))}");
            Console.WriteLine($"[DEBUG] Result: {(valid ? "MATCH FOUND ✅" : "NO MATCH ❌")}");


            // Final validation check
            if (!valid)
            {
                throw ResponseStatusFactory.BadRequest("Invalid promo code!");
            }   
        }

        public async Task<ComputeDiscountResponse> ComputeAsync(string category, List<CategoryItem> categoryItems, decimal priceAmount)
        {
            DataModel.Model.PromoCode promoCode = await GetPromoCodeAsync();
            if (FormatValue.IsNull(promoCode))
            {
                throw ResponseStatusFactory.NotFound($"There is no active promo code - {_code}");
            }

            ThrowIfNotValid(promoCode, categoryItems);

            return await PromoCodeOperation.GetPromoCodeDiscountAsync(_accountID, _code, categoryItems, _context);
        }

        protected bool IsValidPromoCode(DataModel.Model.PromoCode promoCode, List<string> categoryIDs)
        {
            if ((StatusStateType.StringToStatus(promoCode.StatusState) == StatusStateType.Type.Inactive))
            {
                return false;
            }

            bool isValid = false;
            foreach (string categoryID in categoryIDs)
            {
                PromoCodeCategoryItem categoryItem = promoCode.CategoryItems.Find(item => FormatValue.IsEqual(item.CategoryID, categoryID));
                if (FormatValue.NotNull(categoryItem))
                {
                    isValid = true;
                    break;
                }
            }

            return isValid;
        }

        public async Task<ValidateCodeResponse> ValidateAsync(string category, List<string> categoryIDs)
        {
            DataModel.Model.PromoCode promoCode = await GetPromoCodeAsync();
            if (FormatValue.IsNull(promoCode))
            {
                throw ResponseStatusFactory.BadRequest($"There is no active promo code - {_code}");
            }

            if (!IsValidPromoCode(promoCode, categoryIDs))
            {
                throw ResponseStatusFactory.BadRequest($"Invalid promo code!");
            }

            return await PromoCodeOperation.ValidateCodeAsync(_accountID, _code, _context);
        }
    }
}
