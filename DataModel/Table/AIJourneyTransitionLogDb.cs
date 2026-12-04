using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("AIJourneyTransitionLog")]
    public sealed class AIJourneyTransitionLogDb
    {
        [PrimaryKey]
        public string TransitionLogID { get; set; } =
            FormatValue.NewID();

        public string JourneyInstanceID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ConversationID { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string JourneyType { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string FromStage { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string FromStatus { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ToStage { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ToStatus { get; set; } =
            DefaultValue.EMPTY_STRING;

        public string ActionType { get; set; } =
            DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } =
            DateTime.UtcNow;

        public long CreateDateEpochMs { get; set; } =
            DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
