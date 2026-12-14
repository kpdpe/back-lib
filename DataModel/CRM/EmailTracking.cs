using Amazon.DynamoDBv2;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class EmailTracking
    {
        // Failure states must not be cleared by delayed send/delivery/open notifications.
        public static int StatusPriority(string? status) => status?.Trim().ToLowerInvariant() switch
        {
            "send" => 1,
            "open" => 2, // Legacy records used Open as a delivery status.
            "delivery" => 2,
            "reject" => 3,
            "bounce" => 4,
            "complaint" => 5,
            _ => 0
        };

        public static Dictionary<string, object> OpenChanges(CRMEmailDeliveryDb email, DateTime timestamp)
        {
            var changes = new Dictionary<string, object>();
            if (email.IsTest || email.OpenTrackingRestricted) return changes;
            if (email.ReadStatus != "read") changes[nameof(email.ReadStatus)] = "read";
            if (!email.OpenDateTime.HasValue || timestamp < email.OpenDateTime.Value)
                changes[nameof(email.OpenDateTime)] = timestamp;
            return changes;
        }

        public static Dictionary<string, object> EventChanges(CRMEmailDeliveryDb email,
            string eventType, DateTime timestamp, string messageID, string source)
        {
            string status = eventType?.Trim().ToLowerInvariant() ?? "";
            if (status == "open") return OpenChanges(email, timestamp);
            if (status == "click")
            {
                var clicked = new Dictionary<string, object>();
                if (email.ReadStatus != "read") clicked[nameof(email.ReadStatus)] = "read";
                if (!email.ClickedAt.HasValue || timestamp < email.ClickedAt.Value) clicked[nameof(email.ClickedAt)] = timestamp;
                return clicked;
            }
            if (StatusPriority(status) == 0) return new();

            var changes = new Dictionary<string, object>();
            // Preserve independent first-event timestamps even when the terminal status changes.
            var timestampField = status switch { "send" => nameof(email.SentAt), "bounce" => nameof(email.BouncedAt),
                "complaint" => nameof(email.ComplainedAt), "reject" => nameof(email.RejectedAt), _ => null };
            if (timestampField != null)
            {
                var previous = (DateTime?)typeof(CRMEmailDeliveryDb).GetProperty(timestampField).GetValue(email);
                if (!previous.HasValue || timestamp < previous.Value) changes[timestampField] = timestamp;
            }
            int incoming = StatusPriority(status), current = StatusPriority(email.DeliveryStatus);
            if (incoming > current || (incoming == current &&
                (!email.DeliveryStatusDateTime.HasValue || timestamp > email.DeliveryStatusDateTime.Value)))
            {
                changes[nameof(email.DeliveryStatus)] = status;
                changes[nameof(email.DeliveryStatusDateTime)] = timestamp;
            }
            // The first actual delivery notification supplies delivery time, even if a complaint arrived first.
            if (status == "delivery" && (!email.DeliveredAt.HasValue || timestamp < email.DeliveredAt.Value))
            {
                changes[nameof(email.DeliveredAt)] = timestamp;
                changes[nameof(email.DeliveryDateTime)] = timestamp;
                changes[nameof(email.DeliveryDate)] = timestamp.ToString("yyyy-MM-dd");
                changes[nameof(email.DeliveryMonth)] = timestamp.ToString("yyyy-MM");
            }
            if (!string.IsNullOrWhiteSpace(messageID) && email.SESMessageID != messageID)
                changes[nameof(email.SESMessageID)] = messageID;
            if (!string.IsNullOrWhiteSpace(source) && email.FromEmail != source)
                changes[nameof(email.FromEmail)] = source;
            return changes;
        }

        public static Dictionary<string, object> ContactChanges(DonorContactDb contact, string eventType, DateTime timestamp)
        {
            var changes = new Dictionary<string, object>();
            string status = eventType?.Trim().ToLowerInvariant() ?? "";
            if (status == "open" || status == "click") return changes;
            // A spam complaint withdraws email consent; a bounce is a delivery failure,
            // not a consent change. Provider suppression remains the sending authority.
            if (status == "complaint" && contact.EmailOptIn)
            {
                changes[nameof(contact.EmailOptIn)] = false;
                changes[nameof(contact.LastUpdateEmailOptin)] = timestamp;
            }
            if (StatusPriority(status) > StatusPriority(contact.EmailDeliveryStatus))
                changes[nameof(contact.EmailDeliveryStatus)] = status;
            if (StatusPriority(status) > 0 && timestamp > contact.LastContactDate)
                changes[nameof(contact.LastContactDate)] = timestamp;
            return changes;
        }

        public static Dictionary<string, object> ActionChanges(CRMEmailDeliveryDb email, string actionID,
            ActionTracking incoming, bool conversion, DateTime timestamp)
        {
            if (string.IsNullOrWhiteSpace(actionID)) throw new ArgumentException("Action ID is required.");
            var changes = new Dictionary<string, object>();
            if (email.ReadStatus != "read") changes[nameof(email.ReadStatus)] = "read";
            var processed = new List<string>(email.ProcessedTrackingTransactions ?? new List<string>());
            // Retain the last IDs from pre-revision records before replacing a transaction summary.
            foreach (var previous in (email.ActionsTracking ?? new Dictionary<string, ActionTracking>()).Values)
                if (!string.IsNullOrWhiteSpace(previous.TransactionID) && !processed.Contains(previous.TransactionID.Trim()))
                    processed.Add(previous.TransactionID.Trim());
            string transaction = incoming.TransactionID?.Trim() ?? "";
            if (conversion && !string.IsNullOrEmpty(transaction) && processed.Contains(transaction))
                return changes;

            // Clone the map and its values: retry calculations must not mutate a previously read snapshot.
            var actions = (email.ActionsTracking ?? new Dictionary<string, ActionTracking>())
                .ToDictionary(p => p.Key, p => new ActionTracking
                {
                    ActionID = p.Value.ActionID, ActionName = p.Value.ActionName,
                    ActionPage = p.Value.ActionPage, ActionAmount = p.Value.ActionAmount,
                    ActionOutcome = p.Value.ActionOutcome, CampaignID = p.Value.CampaignID,
                    TransactionDate = p.Value.TransactionDate, TransactionID = p.Value.TransactionID
                });
            string campaign = incoming.CampaignID?.Trim() ?? "";
            var match = actions.FirstOrDefault(p => p.Value.ActionID == actionID &&
                (p.Value.CampaignID?.Trim() ?? "") == campaign);
            bool adoptingCampaign = false;
            if (match.Value == null && conversion)
            {
                match = actions.FirstOrDefault(p => p.Value.ActionID == actionID && string.IsNullOrWhiteSpace(p.Value.CampaignID));
                adoptingCampaign = match.Value != null;
            }
            string key = match.Key;
            var action = match.Value;
            if (action == null)
            {
                key = actionID;
                if (actions.ContainsKey(key))
                {
                    string prefix = actionID + ":" + Uri.EscapeDataString(campaign);
                    key = prefix;
                    for (int suffix = 1; actions.ContainsKey(key); suffix++) key = prefix + ":" + suffix;
                }
                action = new ActionTracking { ActionID = actionID, CampaignID = campaign };
                actions.Add(key, action);
            }
            if (!string.IsNullOrWhiteSpace(incoming.ActionName)) action.ActionName = incoming.ActionName;
            if (!string.IsNullOrWhiteSpace(incoming.ActionPage)) action.ActionPage = incoming.ActionPage;
            if (conversion)
            {
                action.ActionAmount = adoptingCampaign ? incoming.ActionAmount : action.ActionAmount + incoming.ActionAmount;
                action.ActionOutcome = incoming.ActionOutcome;
                action.CampaignID = campaign;
                action.TransactionDate = timestamp;
                action.TransactionID = transaction;
                if (!string.IsNullOrEmpty(transaction)) processed.Add(transaction);
                changes[nameof(email.ProcessedTrackingTransactions)] = processed;
            }
            else if (match.Value == null || incoming.ActionAmount > 0 || !string.IsNullOrWhiteSpace(incoming.ActionOutcome))
            {
                // A repeat click must not replace the date or amount of a completed transaction.
                if (incoming.ActionAmount > 0) action.ActionAmount = incoming.ActionAmount;
                if (!string.IsNullOrWhiteSpace(incoming.ActionOutcome)) action.ActionOutcome = incoming.ActionOutcome;
                action.TransactionDate = timestamp;
            }
            changes[nameof(email.ActionsTracking)] = actions;
            return changes;
        }

        public static async Task<CRMEmailDeliveryDb?> UpdateAsync(string emailID,
            Func<CRMEmailDeliveryDb, Dictionary<string, object>> calculate, ILambdaContext? context,
            IAmazonDynamoDB? client = null)
        {
            for (int attempt = 0; attempt < 8; attempt++)
            {
                var email = await DbCRUD<CRMEmailDeliveryDb>.ReadConsistentAsync(emailID, context, client);
                if (email == null) return null;
                var changes = calculate(email);
                if (changes.Count == 0) return email;
                changes[nameof(email.LastUpdate)] = DateTime.UtcNow;
                if (await DbCRUD<CRMEmailDeliveryDb>.TryUpdateVersionedAsync(emailID,
                    nameof(email.TrackingVersion), email.TrackingVersion, changes, context, client))
                {
                    foreach (var change in changes)
                    {
                        var property = typeof(CRMEmailDeliveryDb).GetProperty(change.Key)
                            ?? throw new ArgumentException("Unknown tracking field: " + change.Key);
                        property.SetValue(email, change.Value);
                    }
                    email.TrackingVersion++;
                    return email;
                }
                await Task.Delay(10 * (attempt + 1));
            }
            throw new InvalidOperationException("Email tracking update conflicted repeatedly; retry the event.");
        }

        public static async Task UpdateContactAsync(string contactID, string eventType, DateTime timestamp, ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(contactID)) return;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                var contact = await DbCRUD<DonorContactDb>.ReadConsistentAsync(contactID, context);
                if (contact == null) return;
                var changes = ContactChanges(contact, eventType, timestamp);
                if (changes.Count == 0 || await DbCRUD<DonorContactDb>.TryPatchAsync(contactID,
                    contact.OrganizationID, contact, changes, context)) return;
                await Task.Delay(10 * (attempt + 1));
            }
            throw new InvalidOperationException("Contact tracking update conflicted repeatedly; retry the event.");
        }
    }
}
