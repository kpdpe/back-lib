using System;
using System.Net;
using System.Text;

namespace ScanPay.SponsorshipPackage.Model;

public static class SponsorshipEmailTemplate
{
    private static string E(string value) => WebUtility.HtmlEncode(value ?? "");
    private static string Paragraph(string text) => "<p style=\"margin:0 0 16px;font-size:16px;line-height:1.6;color:#46536b\">" + E(text) + "</p>";
    private static string Detail(string label, string value) => string.IsNullOrWhiteSpace(value) ? "" :
        "<tr><td style=\"padding:12px 16px 12px 0;vertical-align:top;font-size:16px;line-height:1.5;color:#46536b;width:36%;overflow-wrap:anywhere;word-break:break-word\">" + E(label) +
        "</td><td style=\"padding:12px 0;vertical-align:top;font-size:16px;line-height:1.5;color:#17233d;overflow-wrap:anywhere;word-break:break-word\">" + E(value) + "</td></tr>";
    private static string Details(string rows) => "<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"table-layout:fixed;margin:8px 0 24px;border-top:1px solid #e5e7ef;border-bottom:1px solid #e5e7ef\">" + rows + "</table>";

    public static string Access(string link, string eventName = "", string packageName = "")
    {
        string details = string.IsNullOrWhiteSpace(eventName) && string.IsNullOrWhiteSpace(packageName) ? "" : Details(Detail("Event", eventName) + Detail("Sponsorship", packageName));
        return Layout("Your tickets & admissions", "SECURE TICKET ACCESS",
            Paragraph("Your secure link is ready. Open your ticket page to view your tickets and manage any admissions included with your sponsorship.") + details +
            Button("View tickets", link) +
            "<div style=\"margin-top:22px;padding:16px;background:#f6f4fa;border-radius:8px\"><p style=\"margin:0 0 8px;font-size:16px;font-weight:bold;color:#24324a\">From your ticket page</p><ul style=\"margin:0;padding-left:18px;font-size:16px;line-height:1.7;color:#46536b\"><li>View and resend your existing tickets</li><li>Claim available sponsorship admissions</li><li>Send available admissions to your guests</li></ul></div>",
            "No account required. This private link expires in 30 days. To share an admission, use the guest option on your ticket page instead of forwarding this link.");
    }

    public static string Message(string title, string message)
    {
        var content = new StringBuilder(); var rows = new StringBuilder();
        void Flush() { if (rows.Length > 0) { content.Append(Details(rows.ToString())); rows.Clear(); } }
        foreach (var line in (message ?? "").Replace("\r", "").Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            int urlStart = line.IndexOf("https://", StringComparison.Ordinal);
            if (urlStart >= 0 && Uri.TryCreate(line.Substring(urlStart).Trim(), UriKind.Absolute, out var uri) && uri.Scheme == "https")
            {
                Flush(); string label = line.Substring(0, urlStart).Trim().TrimEnd(':');
                if (label.StartsWith("Manage your sponsorship logo", StringComparison.OrdinalIgnoreCase)) label = "Manage sponsor logo";
                content.Append(Button(string.IsNullOrWhiteSpace(label) ? "View tickets" : label, uri.AbsoluteUri));
            }
            else
            {
                int colon = line.IndexOf(':');
                if (colon > 0 && colon < 30) { if(line.StartsWith("Event:",StringComparison.Ordinal)) Flush(); rows.Append(Detail(line.Substring(0,colon),line.Substring(colon+1).Trim())); }
                else { Flush(); content.Append(Paragraph(line)); }
            }
        }
        Flush();
        return Layout(title == "Sponsorship purchase confirmation" ? "Thank you for your sponsorship" : title, "SPONSORSHIP & TICKETS", content.ToString(), "Keep this email for your records. Manage tickets and admissions using the links above.");
    }

    public static string Ticket(string eventName, string ticketType, string link, string qrUrl, string location = "")
    {
        return Layout(string.IsNullOrWhiteSpace(eventName) ? "Your event ticket" : eventName, "YOUR EVENT ADMISSION",
            Paragraph("Your ticket is ready. Show the QR code below at check-in, or open your ticket using the button.") +
            Details(Detail("Admission", ticketType) + Detail("Venue", location)) +
            "<table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\"><tr><td align=\"center\" style=\"padding:16px;background:#f7f8fb;border:1px solid #e5e7ef;border-radius:8px\"><p style=\"margin:0 0 12px;font-size:14px;font-weight:bold;color:#46536b\">SHOW AT CHECK-IN</p><img width=\"168\" height=\"168\" style=\"display:block;width:168px;max-width:100%;height:auto;background:#ffffff\" alt=\"Your admission QR code\" src=\"" + E(qrUrl) +
            "\"><p style=\"margin:12px 0 0;font-size:14px;line-height:1.5;color:#46536b\">Keep this code available when you arrive.</p></td></tr></table>" +
            Button("Open ticket", link), "Keep this email for entry. Each QR code belongs to one ticket. Event details and admission information are available on your ticket page.");
    }

    private static string Button(string label, string link) => "<table role=\"presentation\" cellspacing=\"0\" cellpadding=\"0\" width=\"240\" style=\"width:240px;max-width:100%;margin:20px 0 0\"><tr><td bgcolor=\"#5b2ca0\" style=\"border-radius:6px;text-align:center\"><a href=\"" + E(link) + "\" style=\"display:block;padding:16px 12px;color:#ffffff;font-family:Arial,Helvetica,sans-serif;font-size:16px;line-height:24px;font-weight:bold;text-decoration:none\">" + E(label) + "</a></td></tr></table>";

    private static string Layout(string title, string eyebrow, string content, string footer) => "<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>" + E(title) +
        "</title></head><body style=\"margin:0;padding:0;background:#f4f5f9;color:#24324a;font-family:Arial,Helvetica,sans-serif;font-size:16px;line-height:1.6;-webkit-text-size-adjust:100%\"><table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\"><tr><td align=\"center\" style=\"padding:16px 10px\"><table role=\"presentation\" width=\"100%\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:100%;max-width:600px;background:#ffffff;border:1px solid #e0e5ef;border-radius:10px\"><tr><td style=\"padding:24px 20px;border-top:4px solid #5b2ca0\"><p style=\"margin:0 0 10px;font-size:14px;line-height:1.4;letter-spacing:1.2px;font-weight:bold;color:#6d5791\">" + E(eyebrow) +
        "</p><h1 style=\"margin:0 0 16px;font-size:28px;line-height:1.3;color:#101348;overflow-wrap:anywhere\">" + E(title) +
        "</h1>" + content + "</td></tr><tr><td style=\"padding:16px 20px;border-top:1px solid #e5e7ef;font-size:14px;line-height:1.6;color:#46536b\">" + E(footer) + "</td></tr></table></td></tr></table></body></html>";
}


