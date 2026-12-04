using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model
{
    public static class MarketingReferralTokens
    {
        public static Task ApplyAsync(string content, DonorContact contact,
            Dictionary<string, object> tokens, ILambdaContext context) =>
            ApplyAsync(content, contact, tokens,
                id => DbCRUD<AccountDb>.ReadAsync(id, context),
                account => FormatValue.ReferralUrl(
                    Uri.EscapeDataString(account.AccountID),
                    AccountType.StringToType(account.AccountType) == AccountType.Type.Organization
                        ? "organizationid" : "individualid",
                    Uri.EscapeDataString(account.ReferralInfo.ProgramID),
                    Uri.EscapeDataString(account.ReferralInfo.ReferralCode), context));

        public static async Task ApplyAsync(string content, DonorContact contact,
            Dictionary<string, object> tokens, Func<string, Task<AccountDb>> readAccount,
            Func<AccountDb, string> referralUrl)
        {
            if (string.IsNullOrEmpty(content) ||
                (!content.Contains("[EMAIL_REFERRAL_URL]") && !content.Contains("[REFERRAL_URL]") &&
                 !content.Contains("[REFERRAL_CODE]"))) return;

            // Never substitute the sending organization's account or a caller-supplied referral.
            if (contact == null || string.IsNullOrWhiteSpace(contact.UserID))
                throw ResponseStatusFactory.BadRequest("Referral newsletter requires a CRM contact linked to the recipient's GiveAnywhere account (user_id).");
            var account = await readAccount(contact.UserID);
            if (account == null || account.AccountID != contact.UserID ||
                string.IsNullOrWhiteSpace(account.ReferralInfo?.ReferralCode) ||
                string.IsNullOrWhiteSpace(account.ReferralInfo?.ProgramID))
                throw ResponseStatusFactory.BadRequest("Recipient's GiveAnywhere account has no valid referral code and program. Referral newsletter was not sent.");

            string url = referralUrl(account);
            if (!Uri.TryCreate(url, UriKind.Absolute, out var parsed) || parsed.Scheme != "https")
                throw ResponseStatusFactory.BadRequest("Recipient referral URL is invalid.");
            string subject = "Discover GiveAnywhere";
            string body = "Hi,\r\n\r\nI wanted to introduce you to GiveAnywhere, a fundraising platform for nonprofits.\r\n\r\n" +
                "Learn more using my referral link:\r\n" + url +
                "\r\n\r\nI thought this might be useful for your organization.";
            tokens["[EMAIL_REFERRAL_URL]"] = WebUtility.HtmlEncode(
                "mailto:?subject=" + Uri.EscapeDataString(subject) + "&body=" + Uri.EscapeDataString(body));
            tokens["[REFERRAL_URL]"] = WebUtility.HtmlEncode(url);
            tokens["[REFERRAL_CODE]"] = WebUtility.HtmlEncode(account.ReferralInfo.ReferralCode);
        }
    }
}
