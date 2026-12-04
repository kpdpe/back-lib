using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataStoreModel.Model
{
    interface ICommand
    {
        Task<CommandResult> ExecuteAsync(string sqlStatement="");
    }
}
