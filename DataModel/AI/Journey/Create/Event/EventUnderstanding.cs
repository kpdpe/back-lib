using System;
using System.Collections.Generic;

namespace ScanPay.DataModel.Model
{
    public class EventUnderstanding
    {
        public string EventType
        {
            get;
            set;
        } = string.Empty;

        public string PrimaryPurpose
        {
            get;
            set;
        } = string.Empty;

        public string Cause
        {
            get;
            set;
        } = string.Empty;

        public decimal? FundraisingGoal
        {
            get;
            set;
        }

        public double Confidence
        {
            get;
            set;
        }

        public bool RecommendationReady
        {
            get;
            set;
        }

        public Dictionary<string, object?> KnownFacts
        {
            get;
            set;
        } =
            new Dictionary<string, object?>(
                StringComparer.OrdinalIgnoreCase);

        public List<string> MissingUnderstandingFields
        {
            get;
            set;
        } =
            new List<string>();

        public string ClarifyingQuestion
        {
            get;
            set;
        } = string.Empty;
    }
}