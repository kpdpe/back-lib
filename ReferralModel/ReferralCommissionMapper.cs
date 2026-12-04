using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Referral.Model
{
    public static class ReferralCommissionMapper
    {
        public static ReferralCommission ToModel(this ReferralCommissionDb db)
        {
            if (db == null)
                return null;

            return new ReferralCommission
            {
                CommissionID = db.CommissionID,
                ReferrerAccountID = db.ReferrerAccountID,
                RefereeAccountID = db.RefereeAccountID,
                ProgramID = db.ProgramID,
                ProgramName = db.ProgramName,

                SourceTransactionID = db.SourceTransactionID,
                SourceTransactionType = db.SourceTransactionType,
                SourceTransactionTypeID = db.SourceTransactionTypeID,

                CommissionType = db.CommissionType,
                Status = db.Status,

                CommissionAmount = db.CommissionAmount,
                Currency = db.Currency,

                EarnedDate = db.EarnedDate,
                AvailableDate = db.AvailableDate,
                PaidDate = db.PaidDate,

                CreateDate = db.CreateDate,
                LastUpdateDate = db.LastUpdate,

                Notes = db.Notes
            };
        }

        public static List<ReferralCommission> ToModelList(this List<ReferralCommissionDb> dbList)
        {
            if (dbList == null || dbList.Count == 0)
                return new List<ReferralCommission>();

            return dbList.Select(x => x.ToModel()).ToList();
        }
    }
}
