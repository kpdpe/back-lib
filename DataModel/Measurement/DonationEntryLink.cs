using System;
using System.Linq;
namespace ScanPay.DataModel.Model;
public static class DonationEntryLink {
 // Only called by known QR-image and donation-button publishers; generic redirects remain unclassified.
 public static string Tag(string url, string source) {
  if (source is not ("qr_scan" or "donate_button" or "campaign_link" or "referral") ||
      !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http")) return url;
  int hash = url.IndexOf('#'); string fragment = hash < 0 ? "" : url.Substring(hash);
  string main = hash < 0 ? url : url.Substring(0, hash); int question = main.IndexOf('?');
  string path = question < 0 ? main : main.Substring(0, question);
  string query = question < 0 ? "" : main.Substring(question + 1);
  var fields = query.Split('&', StringSplitOptions.RemoveEmptyEntries)
    .Where(part => !Uri.UnescapeDataString(part.Split('=')[0]).Equals("gany_entry_source", StringComparison.OrdinalIgnoreCase));
  return path + "?" + string.Join("&", fields.Append("gany_entry_source=" + source)) + fragment;
 }
}
