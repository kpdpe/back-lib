using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.DataModel.Model
{
    public partial class DataOperation
    {
        public static async Task<List<DataFieldItem>> ValidateAuctionAdditionalInfoAsync(string organizationID,
            string itemID, List<DataFieldItem>? answers, ILambdaContext context)
        {
            var item = await DbCRUD<AuctionItemDb>.ReadAsync(itemID, context);
            var auction = item == null ? null : await DbCRUD<EventDb>.ReadAsync(item.EventID, context);
            if (auction == null || !FormatValue.IsEqual(auction.AccountID, organizationID))
                throw ResponseStatusFactory.BadRequest("Invalid auction for this checkout.");
            var fields = auction.RequireAdditionalInfo
                ? await GetDataFieldsAsync(auction.EventID, context) ?? new List<DataField>()
                : new List<DataField>();
            return AdditionalInformationValidator.Validate(fields, answers);
        }

        // Callers must verify ownership of the parent channel before entering this method.
        public static async Task ApplyDataFieldChangeAsync(string source, string sourceID,
            DataFieldChange change, ILambdaContext context)
        {
            var existing = await GetDataFieldsAsync(sourceID, context, false) ?? new List<DataField>();
            if (change.Action == "create")
            {
                if (change.Field == null) throw ResponseStatusFactory.BadRequest("A data request is required.");
                ValidateDefinition(change.Field);
                change.Field.Source = source;
                change.Field.SourceID = sourceID;
                change.Field.PrivateID = "";
                change.Field.PrivacyState = "public";
                await CreateDataFieldAsync(source, sourceID, change.Field, context);
                return;
            }
            if (change.Action == "delete")
            {
                RequireEditableField(existing, change.FieldID);
                await RemoveDataFieldAsync(sourceID, change.FieldID, context);
                return;
            }
            if (change.Action != "update" || change.Fields == null || change.Fields.Count == 0)
                throw ResponseStatusFactory.BadRequest("Specify a valid data request change.");

            // Validate the whole batch before writing any of it.
            foreach (var field in change.Fields)
            {
                RequireEditableField(existing, field.DataFieldID);
                ValidateDefinition(field);
                field.Source = source;
                field.SourceID = sourceID;
                field.PrivateID = "";
                field.PrivacyState = "public";
            }
            foreach (var field in change.Fields)
                await UpdateDataFieldAsync(sourceID, field.DataFieldID, field, context);
        }

        private static void RequireEditableField(List<DataField> fields, string id)
        {
            var field = fields.FirstOrDefault(item => item.DataFieldID == id);
            if (field == null || !string.IsNullOrWhiteSpace(field.PrivateID) || field.PrivacyState != "public")
                throw ResponseStatusFactory.Forbidden("This data request cannot be changed.");
        }

        private static void ValidateDefinition(DataField field)
        {
            string[] types = { "Text", "Date", "Phone", "Boolean", "Email", "Numeric", "Time", "List" };
            if (string.IsNullOrWhiteSpace(field.Label) || !types.Contains(field.Type) || field.DisplayOrder < 1)
                throw ResponseStatusFactory.BadRequest("A field label, valid type, and display order are required.");
            field.Label = field.Label.Trim();
            if (field.Type == "Email") field.Regex = DataField.REGEX_EMAIL;
            else if (field.Type == "Phone") field.Regex = DataField.REGEX_PHONE;
        }
    }
}
