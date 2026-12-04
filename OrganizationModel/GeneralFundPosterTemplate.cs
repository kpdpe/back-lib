using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace ScanPay.Organization.Model
{
    /// <summary>Offering-only HTML template consumed by the existing HTML-to-PDF service.</summary>
    public static class GeneralFundPosterTemplate
    {
        public static string MissionSummary(string description)
        {
            string plain = Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(description ?? "", "<[^>]*>", " ")), @"\s+", " ").Trim();
            if (plain.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 65) return plain;
            string summary = "";
            foreach (Match sentence in Regex.Matches(plain, @"[^.!?]+[.!?]+(?=\s|$)"))
            {
                string next = (summary + " " + sentence.Value).Trim();
                if (next.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 65) break;
                summary = next;
            }
            return summary;
        }

        public static string Render(string displayName, string legalName, string ein, string address,
            string website, string logo, string image, string qrImage, string donationUrl, string description)
        {
            string mission = MissionSummary(description);
            if (string.IsNullOrWhiteSpace(mission)) throw new InvalidOperationException("A complete mission summary is required. Use the General Fund poster editor.");
            if (!SafeUrl(qrImage) || !SafeUrl(donationUrl)) throw new InvalidOperationException("The saved General Fund QR code and donation URL are required.");
            var assembly = typeof(GeneralFundPosterTemplate).Assembly;
            using var templateStream = assembly.GetManifestResourceStream("GeneralFundPoster.Template");
            using var reader = new StreamReader(templateStream ?? throw new InvalidOperationException("General Fund template is unavailable."));
            using var logoStream = assembly.GetManifestResourceStream("GeneralFundPoster.Logo");
            using var bytes = new MemoryStream();
            (logoStream ?? throw new InvalidOperationException("Official logo is unavailable.")).CopyTo(bytes);
            string digits = Regex.Replace(ein ?? "", @"[-\s]", "");
            string formattedEin = Regex.IsMatch(digits, @"^\d{9}$") ? digits.Substring(0, 2) + "-" + digits.Substring(2) : "Not provided";
            string Encode(string value) => WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(value) ? "Not provided" : value);
            var tokens = new System.Collections.Generic.Dictionary<string, string>
            {
                ["display_name"] = Encode(displayName), ["legal_name"] = Encode(legalName),
                ["ein"] = Encode(formattedEin), ["address"] = Encode(address), ["mission"] = Encode(mission),
                ["image"] = SafeUrl(image) ? Encode(image) : "",
                ["qr_image"] = Encode(qrImage), ["donation_url"] = Encode(donationUrl),
                ["organization_logo"] = SafeUrl(logo) ? "<img class=\"org-logo\" src=\"" + Encode(logo) + "\" alt=\"Organization logo\">" : "",
                ["website"] = string.IsNullOrWhiteSpace(website) ? "" : "<p>Website: " + Encode(website) + "</p>",
                ["brand_logo"] = "data:image/png;base64," + Convert.ToBase64String(bytes.ToArray())
            };
            // Single-pass token replacement: user content can never introduce template directives.
            return Regex.Replace(reader.ReadToEnd(), @"\{\{([a-z_]+)\}\}", match => tokens[match.Groups[1].Value]);
        }

        private static bool SafeUrl(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme == "https" && string.IsNullOrEmpty(uri.UserInfo);
    }
}
