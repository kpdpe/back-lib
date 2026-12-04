using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataStoreModel.Model
{
    public class CommandResult : BaseLambdaClass
    {
        protected List<Dictionary<string, object>> _items = new List<Dictionary<string, object>>();

        public CommandResult(ILambdaContext context)
            : base(context)
        {
        }

        public CommandResult(List<Dictionary<string, object>> items, ILambdaContext context)
        {
            _context = context;
        }

        public void OutputResult()
        {
            foreach (var item in _items)
            {
                foreach (KeyValuePair<string, object> pair in item)
                {
                    Logger.LogLine($"Key: {pair.Key}", _context);
                    Logger.LogLine($"Val: {pair.Value}", _context);
                }
            }
        }

        public void AddRow(Dictionary<string, object> row)
        {
            // DEEP COPY
            Dictionary<string, object> newRow = new Dictionary<string, object>();
            if (FormatValue.NotNull(row))
            {
                foreach (var kvp in row)
                {
                    newRow.Add(kvp.Key, kvp.Value);
                }

                _items.Add(newRow);
            }
        }

        public int ItemCount { get { return _items.Count; } }

        public List<Dictionary<string, object>> Items { get { return _items; } }
    }
}
