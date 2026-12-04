using System;
namespace ScanPay.Utility.Model
{
    /// <summary>Opt-in compatibility for properties representing a nonprofit,
    /// not an acting user, payment, referral or financial account.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class OrganizationIdentityAttribute : Attribute { }
}
