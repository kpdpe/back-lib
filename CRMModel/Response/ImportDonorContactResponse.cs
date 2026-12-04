using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.CRM.Model
{
    public class ImportDonorContactResponse : LambdaResponse
    {
        [JsonProperty("total_rows")]
        public long TotalRows { get; set; }
        [JsonProperty("rows_succeeded")]
        public long RowsSucceeded { get; set; }
        [JsonProperty("rows_skipped")]
        public long RowsSkipped { get; set; }
        [JsonProperty("rows_failed")]
        public long RowsFailed { get; set; }
        [JsonProperty("contacts_unchanged")]
        public long ContactsUnchanged { get; set; }
        [JsonProperty("groups_created")]
        public long GroupsCreated { get; set; }
        [JsonProperty("group_assignments_created")]
        public long GroupAssignmentsCreated { get; set; }
        [JsonProperty("duplicate_rows_merged")]
        public long DuplicateRowsMerged { get; set; }
        [JsonProperty("row_errors")]
        public List<ImportContactRowError> RowErrors { get; set; } = new List<ImportContactRowError>();
        [JsonProperty("warnings")]
        public List<string> Warnings { get; set; } = new List<string>();
        [JsonProperty("contacts_imported")]
        public long ContactsImported { get; set; } = 0;

        [JsonProperty("contacts_updated")]
        public long ContactsUpdated { get; set; } = 0;

        [JsonProperty("contacts_not_imported")]
        public long ContactsNotImported { get; set; } = 0;

        [JsonProperty("import_file_url")]
        public string ImportFileUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("not_imported_contacts_url")]
        public string ProblemContactsUrl { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class ImportContactRowError
    {
        [JsonProperty("row")]
        public int Row { get; set; }
        [JsonProperty("field")]
        public string Field { get; set; } = "";
        [JsonProperty("code")]
        public string Code { get; set; } = "";
        [JsonProperty("message")]
        public string Message { get; set; } = "";
    }
}
