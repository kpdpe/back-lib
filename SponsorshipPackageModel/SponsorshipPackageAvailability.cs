using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;

namespace ScanPay.SponsorshipPackage.Model
{
    public static class SponsorshipPackageAvailability
    {
        public static async Task<List<DataModel.Model.SponsorshipPackage>> ReadAsync(
            string organizationID, IEnumerable<string> packageIDs,
            Func<string, Task<SponsorshipPackageDb>> read,
            Func<SponsorshipPackageDb, DataModel.Model.SponsorshipPackage> map)
        {
            var result = new List<DataModel.Model.SponsorshipPackage>();
            foreach (string id in packageIDs.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct())
            {
                var record = await read(id);
                if (record != null && record.AccountID == organizationID)
                    result.Add(map(record));
            }
            return result;
        }
    }
}
