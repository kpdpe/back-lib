using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
#nullable enable
    public static class CalendarInviteBuilder
    {
        public sealed record Attendee(string Name, string Email, bool Rsvp = true, string Role = "REQ-PARTICIPANT");

        public sealed record EventSpec(
            DateTime StartUtc,
            DateTime? EndUtc,
            TimeSpan? Duration,
            string Summary,
            string Description,
            string Location,
            string? Uid = null,
            string? OrganizerName = null,
            string? OrganizerEmail = null,
            IReadOnlyList<Attendee>? Attendees = null,
            int Sequence = 0
        );

        /// <summary>
        /// Build a single .ics containing a VEVENT per entry (import-all-at-once).
        /// Set useRequestMethod=true only if you accept the caveat that many clients show RSVP UI for the FIRST event only.
        /// </summary>
        public static byte[] BuildBytes(
            IReadOnlyList<EventSpec> events,
            bool useRequestMethod = false,
            string productId = "-//GiveAnywhere//EN")
        {
            if (events == null || events.Count == 0) throw ResponseStatusFactory.BadRequest("events must have at least one item.");

            // Normalize → UTC + sort
            var evs = events.Select(Normalize).OrderBy(e => e.StartUtc).ToList();

            var sb = new StringBuilder();
            Add(sb, "BEGIN:VCALENDAR");
            Add(sb, "VERSION:2.0");
            Add(sb, "CALSCALE:GREGORIAN");
            Add(sb, $"PRODID:{productId}");
            Add(sb, $"METHOD:{(useRequestMethod ? "REQUEST" : "PUBLISH")}");

            foreach (var e in evs)
            {
                var uid = string.IsNullOrWhiteSpace(e.Uid) ? $"evt-{Guid.NewGuid():N}@giveanywhere" : e.Uid!;
                var end = e.EndUtc ?? e.StartUtc + (e.Duration ?? TimeSpan.FromHours(1));

                Add(sb, "BEGIN:VEVENT");
                Add(sb, $"UID:{uid}");
                Add(sb, $"DTSTAMP:{FmtUtc(DateTime.UtcNow)}");
                Add(sb, $"DTSTART:{FmtUtc(e.StartUtc)}");
                Add(sb, $"DTEND:{FmtUtc(end)}");
                AddFold(sb, $"SEQUENCE:{e.Sequence}");
                AddFold(sb, "STATUS:CONFIRMED");
                AddFold(sb, "TRANSP:OPAQUE");
                AddFold(sb, "CLASS:PUBLIC");
                AddFold(sb, $"SUMMARY:{Esc(e.Summary)}");
                AddFold(sb, $"DESCRIPTION:{EscMultiline(e.Description)}");
                AddFold(sb, $"LOCATION:{Esc(e.Location)}");

                if (useRequestMethod)
                {
                    if (!string.IsNullOrWhiteSpace(e.OrganizerEmail))
                        AddFold(sb, $"ORGANIZER;CN={EscParam(e.OrganizerName ?? "")}:mailto:{e.OrganizerEmail}");

                    if (e.Attendees != null)
                    {
                        foreach (var a in e.Attendees)
                        {
                            var rsvp = a.Rsvp ? "TRUE" : "FALSE";
                            AddFold(sb, $"ATTENDEE;CN={EscParam(a.Name)};RSVP={rsvp};ROLE={EscParam(a.Role)}:mailto:{a.Email}");
                        }
                    }
                }

                Add(sb, "END:VEVENT");
            }

            Add(sb, "END:VCALENDAR");

            // CRLF + UTF-8 bytes
            var ics = sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
            return Encoding.UTF8.GetBytes(ics);

            // --- local helpers ---
            static EventSpec Normalize(EventSpec e)
            {
                static DateTime ForceUtc(DateTime d) => d.Kind == DateTimeKind.Utc ? d : DateTime.SpecifyKind(d, DateTimeKind.Utc);
                var start = ForceUtc(e.StartUtc);
                DateTime? end = e.EndUtc.HasValue ? ForceUtc(e.EndUtc.Value) : null;
                if (end.HasValue && end.Value <= start) throw ResponseStatusFactory.BadRequest("EndUtc must be after StartUtc.");
                return e with { StartUtc = start, EndUtc = end };
            }

            static void Add(StringBuilder sb, string line) => sb.Append(line).Append("\r\n");
            static string FmtUtc(DateTime dt) => dt.ToUniversalTime().ToString("yyyyMMdd'T'HHmmss'Z'");

            static string Esc(string s) => (s ?? string.Empty)
                .Replace(@"\", @"\\").Replace(";", @"\;").Replace(",", @"\,");
            static string EscMultiline(string s) => Esc(s ?? string.Empty).Replace("\r\n", "\\n").Replace("\n", "\\n");
            static string EscParam(string s) => Esc(s);

            // Fold long lines at ~75 chars (safe approximation for ASCII ICS)
            static void AddFold(StringBuilder sb, string line)
            {
                const int limit = 75;
                if (line.Length <= limit) { Add(sb, line); return; }
                int i = 0;
                while (i < line.Length)
                {
                    int take = Math.Min(limit, line.Length - i);
                    sb.Append(line, i, take).Append("\r\n");
                    i += take;
                    if (i < line.Length) sb.Append(' '); // space for continuation
                }
            }
        }
    }
    #nullable restore   // or disable
}
