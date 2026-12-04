using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class AppSettings : AppConfigType
    {
        protected Hashtable? _settings = null;

        protected AppSettings(ILambdaContext? context = null)
            : base(context)
        {
            _settings = new Hashtable();
        }

        public AppSettings(string appName, string environment, ILambdaContext? context = null)
            : base(context)
        {
            _settings = GetSettings(appName, environment);
        }

        public Hashtable? Settings
        {
            get
            {
                return _settings;
            }
            set
            {
#if DEBUG
                if (_settings != null)
                {
                    foreach (DictionaryEntry entry1 in _settings)
                    {
                        LogLine($"Settings1 - key={entry1.Key} value={entry1.Value}");
                    }
                }
#endif
                if (value != null)
                {
                    foreach (DictionaryEntry entry in value)
                    {
                        string key = (string)entry.Key;


#if DEBUG
                        LogLine($"Settings - key={key} value={value[key]}");
#endif
                        if (_settings != null)
                        {
                            if (_settings.ContainsKey(key))
                            {
                                _settings[key] = value[key];
                            }
                            else
                            {
                                _settings.Add(key, value[key]);
                            }
                        }
                    }
                }
            }
        }

        protected Hashtable GetSettings(
            string appName,
            string environment)
        {
            try
            {
                AppConfigDb? dbItem =
                    ConfigStore.GetAppConfig(
                        appName,
                        environment,
                        _context);

                if (dbItem == null ||
                    string.IsNullOrWhiteSpace(dbItem.AppSettings))
                {
                    return new Hashtable();
                }

                return JsonConvert.DeserializeObject<Hashtable>(
                           dbItem.AppSettings)
                       ?? new Hashtable();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                if (_context != null)
                {
                    Logger.Error(
                        "ConfigStore::GetSettings",
                        ex,
                        _context);
                }

                throw;
            }
        }

        public override string GetConfigType()
        {
            return "AppSettings";
        }
    }
}
