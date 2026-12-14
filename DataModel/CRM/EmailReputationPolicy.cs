using System;
using System.Collections.Generic;
using System.Globalization;

namespace ScanPay.DataModel.Model;

public sealed class EmailReputationPolicy
{
    public static EmailReputationPolicy Defaults()
    {
        var policy = new EmailReputationPolicy();
        if (int.TryParse(Environment.GetEnvironmentVariable("EMAIL_HEALTH_MINIMUM_SENDS"), out int minimum) && minimum > 0)
            policy.MinimumSendCount = minimum;
        policy.ComplaintWarningPercent = ConfiguredPercent("EMAIL_COMPLAINT_WARNING", policy.ComplaintWarningPercent);
        policy.ComplaintCriticalPercent = ConfiguredPercent("EMAIL_COMPLAINT_CRITICAL", policy.ComplaintCriticalPercent);
        if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EMAIL_COMPLAINT_ESCALATION")))
            policy.ComplaintEscalationPercent = ConfiguredPercent("EMAIL_COMPLAINT_ESCALATION", Math.Max(0.5, policy.ComplaintCriticalPercent));
        policy.Validate();
        return policy;
    }

    private static double ConfiguredPercent(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            && double.IsFinite(value) && value > 0 && value <= 1 ? value * 100 : fallback;
    public int MinimumSendCount { get; set; } = 1000;
    public int MinimumComplaintCount { get; set; } = 2;
    public int MinimumHardBounceCount { get; set; } = 10;
    public int WindowDays { get; set; } = 30;
    public double ComplaintWarningPercent { get; set; } = 0.05;
    public double ComplaintCriticalPercent { get; set; } = 0.10;
    public double? ComplaintEscalationPercent { get; set; }
    public double HardBounceWarningPercent { get; set; } = 2.0;
    public double HardBounceCriticalPercent { get; set; } = 5.0;
    public int ConsecutiveViolations { get; set; } = 2;
    public int AlertCooldownHours { get; set; } = 24;
    public bool AutomaticRestrictionsEnabled { get; set; }

    public void Validate()
    {
        if (MinimumSendCount < 1 || MinimumSendCount > 10000000 || MinimumComplaintCount < 1 ||
            MinimumHardBounceCount < 1 || WindowDays < 1 || WindowDays > 90 || ConsecutiveViolations < 1 ||
            ConsecutiveViolations > 30 || AlertCooldownHours < 1 || AlertCooldownHours > 720 ||
            !ValidThresholds(ComplaintWarningPercent, ComplaintCriticalPercent) ||
            (ComplaintEscalationPercent.HasValue && !ValidThresholds(ComplaintCriticalPercent, ComplaintEscalationPercent.Value)) ||
            !ValidThresholds(HardBounceWarningPercent, HardBounceCriticalPercent))
            throw new ArgumentException("Invalid email reputation policy thresholds or evaluation window.");
    }

    private static bool ValidThresholds(double warning, double critical) =>
        double.IsFinite(warning) && double.IsFinite(critical) && warning > 0 && warning <= critical && critical <= 100;

    public string Evaluate(IReadOnlyDictionary<string, int> counts)
    {
        Validate();
        int sent = counts.GetValueOrDefault("Send");
        if (sent < MinimumSendCount) return "insufficient_sample";
        int complaints = counts.GetValueOrDefault("Complaint");
        int bounces = counts.GetValueOrDefault("HardBounce");
        double complaintRate = 100.0 * complaints / sent;
        double bounceRate = 100.0 * bounces / sent;
        if (complaints >= MinimumComplaintCount && ComplaintEscalationPercent.HasValue && complaintRate >= ComplaintEscalationPercent.Value)
            return "escalation";
        if ((complaints >= MinimumComplaintCount && complaintRate >= ComplaintCriticalPercent) ||
            (bounces >= MinimumHardBounceCount && bounceRate >= HardBounceCriticalPercent)) return "critical";
        if ((complaints >= MinimumComplaintCount && complaintRate >= ComplaintWarningPercent) ||
            (bounces >= MinimumHardBounceCount && bounceRate >= HardBounceWarningPercent)) return "warning";
        return "healthy";
    }
}
