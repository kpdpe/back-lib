using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace ScanPay.Organization.Model
{
    /// <summary>Shared, ink-friendly fundraising layout used by persisted Offering and Campaign posters.</summary>
    public static class FundraisingPosterTemplate
    {
        public static string PlainText(string value)
        {
            string text = Regex.Replace(value ?? "", @"<(script|style|iframe|object|form|template)\b[^>]*>[\s\S]*?</\1\s*>", "", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, @"<br\s*/?>|</(?:p|div|li|h[1-6]|blockquote|tr)\s*>", "\n", RegexOptions.IgnoreCase);
            text = WebUtility.HtmlDecode(Regex.Replace(text, "<[^>]*>", ""));
            return Regex.Replace(Regex.Replace(text, @"[^\S\r\n]+", " "), @"\n{3,}", "\n\n").Trim();
        }

        public static string Render(bool campaign, string displayName, string legalName, string ein,
            string address, string logo, string image, string qrImage, string donationUrl,
            string title, string tagline, string description, decimal? goal = null,
            decimal? raised = null, string deadline = "", string templateHtml = null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new InvalidOperationException("A stored fundraising title is required.");
            if (!SafeUrl(donationUrl)) throw new InvalidOperationException("A saved donation URL is required.");
            if (!SafeUrl(qrImage) && !Regex.IsMatch(qrImage ?? "", @"^data:image/png;base64,[A-Za-z0-9+/=\r\n]+$"))
                throw new InvalidOperationException("A valid donation QR image is required.");
            var assembly = typeof(FundraisingPosterTemplate).Assembly;
            using var template = assembly.GetManifestResourceStream("FundraisingPoster.Template");
            using var reader = new StreamReader(template ?? throw new InvalidOperationException("Fundraising template unavailable."));
            using var logoStream = assembly.GetManifestResourceStream("GeneralFundPoster.Logo");
            using var bytes = new MemoryStream();
            (logoStream ?? throw new InvalidOperationException("Official logo unavailable.")).CopyTo(bytes);
            string Encode(string value) => WebUtility.HtmlEncode(value ?? "");
            string Photo(string url, string css) => SafeUrl(url) ? "<img class=\"" + css + "\" src=\"" + Encode(url) + "\" alt=\"\">" : "";
            string digits = Regex.Replace(ein ?? "", @"[-\s]", "");
            string legal = string.IsNullOrWhiteSpace(legalName) ? "" : "<div>Legal name: " + Encode(legalName) + "</div>";
            if (Regex.IsMatch(digits, @"^\d{9}$")) legal += "<div>EIN: " + digits.Substring(0, 2) + "-" + digits.Substring(2) + "</div>";
            if (!string.IsNullOrWhiteSpace(address)) legal += "<div>" + Encode(address) + "</div>";
            string finances = "";
            if (campaign && (goal > 0 || raised.HasValue || !string.IsNullOrWhiteSpace(deadline)))
            {
                // The existing fundraising contract is USD; values come from CampaignOperation's collection aggregate.
                string Money(decimal value) => value.ToString("C", CultureInfo.GetCultureInfo("en-US"));
                string goalHtml = goal > 0 ? "<div><b>OUR GOAL</b><strong>" + Money(goal.Value) + "</strong></div>" : "";
                string raisedHtml = raised.HasValue ? "<div><b>AMOUNT RAISED</b><strong>" + Money(raised.Value) + "</strong>" : "";
                if (goal > 0 && raised.HasValue)
                {
                    decimal percent = raised.Value / goal.Value * 100;
                    raisedHtml += "<span>" + Math.Round(percent).ToString(CultureInfo.InvariantCulture) + "% of goal</span><div class=\"track\"><div style=\"width:" + Math.Clamp(percent, 0, 100).ToString(CultureInfo.InvariantCulture) + "%\"></div></div>";
                }
                if (raised.HasValue) raisedHtml += "</div>";
                finances = "<section class=\"finances\">" + goalHtml + raisedHtml + (string.IsNullOrWhiteSpace(deadline) ? "" : "<p>Deadline: " + Encode(deadline) + "</p>") + "</section>";
            }
            var tokens = new System.Collections.Generic.Dictionary<string, string>
            {
                ["organization"] = Encode(displayName), ["organization_logo"] = Photo(logo, "org-logo"),
                ["badge"] = campaign ? "FUNDRAISING CAMPAIGN" : "GENERAL FUND",
                ["title"] = Encode(title), ["tagline"] = Encode(PlainText(tagline)),
                ["hero"] = Photo(image, "hero-image"), ["description"] = Encode(PlainText(description)),
                ["section"] = campaign ? "ABOUT THIS CAMPAIGN" : "OUR MISSION",
                ["finances"] = finances, ["legal"] = legal,
                ["cta"] = campaign ? "DONATE TO THIS CAMPAIGN" : "SUPPORT OUR MISSION",
                ["qr"] = Encode(qrImage), ["url"] = Encode(donationUrl),
                ["brand"] = "data:image/png;base64," + Convert.ToBase64String(bytes.ToArray())
            };
            return Regex.Replace(templateHtml ?? reader.ReadToEnd(), @"\{\{([a-z_]+)\}\}", match => tokens[match.Groups[1].Value]);
        }

        private static bool SafeUrl(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme == "https" && string.IsNullOrEmpty(uri.UserInfo);
    }
}
