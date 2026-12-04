using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System.Collections.Generic;

namespace ScanPay.Utility.Model
{

    public class CacheDictionary<T> : CacheObject<T>
    {
        protected Dictionary<string, T>? _dictItems = null;

        protected CacheDictionary()
            : base()
        {
        }

        public CacheDictionary(string memcachedKey, Dictionary<string, T> dictItems, ILambdaContext context)
            : base(memcachedKey, context)
        {
            _dictItems = dictItems;
        }

        public CacheDictionary(string memcachedKey, ILambdaContext context)
            : base(memcachedKey, context)
        {
            _dictItems = new Dictionary<string, T>();
        }

        public CacheDictionary(string memcachedKey, string memcachedID, ILambdaContext context)
            : base(memcachedKey, memcachedID, context)
        {
            _dictItems = new Dictionary<string, T>();
        }

        public CacheDictionary(string memcachedKey, string memcachedID, Dictionary<string, T> dictItems, ILambdaContext context)
            : base(memcachedKey, memcachedID, context)
        {
            _dictItems = dictItems;
        }

        public Dictionary<string, T>? Dictionary
        {
            get { return _dictItems; }
        }

        // manipulate dictionary item
        public void AddItem(string key, T value)
        {
            if (_dictItems != null)
            {
                _dictItems.Add(key, value);
            }
        }

        // manipulate dictionary item
        public T? GetItem(string key)
        {
            if (_dictItems != null)
            { 
                if (!_dictItems.ContainsKey(key))
                {
                    return default(T);
                } 
            }

            if (_dictItems == null)
            {
                return default(T);
            }

            return _dictItems[key];
        }

        // manipulate dictionary item
        public void DeleteItem(string key)
        {
            if (_dictItems != null)
            {
                if (_dictItems.ContainsKey(key))
                {
                    _dictItems.Remove(key);
                }
            }        
        }

        // manipulate dictionary item
        public void UpdateItem(string key, T value)
        {
            if (_dictItems != null)
            {
                if (_dictItems.ContainsKey(key))
                {
                    _dictItems[key] = value;
                }
            }
        }

        // manipulate cache
        public override bool AddToCache()
        {
            // placeholder - in case more to do for add
            return RefreshCache();
        }

        public override bool RefreshCache()
        {
            bool refreshed = false;

            if (FormatValue.NotEmptyValue(_memcachedKey) && FormatValue.EmptyValue(_memcachedID))
            {
                string keyValue = MemcachedOperation.Get(_memcachedKey);

                if (FormatValue.NotEmptyValue(keyValue))
                {
                    refreshed = MemcachedOperation.Update(_memcachedKey, JsonConvert.SerializeObject(_dictItems));
                }
                else
                {
                    refreshed = MemcachedOperation.Add(_memcachedKey, JsonConvert.SerializeObject(_dictItems));
                }
            }

            if (FormatValue.NotEmptyValue(_memcachedKey) && FormatValue.NotEmptyValue(_memcachedID))
            {
                Dictionary<string, T>? cacheDict = MemcachedStore.GetItem<Dictionary<string, T>>(_memcachedKey, _memcachedID, _context);

                if (cacheDict != null)
                {
                    refreshed = MemcachedStore.UpdateItem<Dictionary<string, T>>(_memcachedKey, _memcachedID, _dictItems, _context);
                }
                else
                {
                    refreshed = MemcachedStore.AddItem<Dictionary<string, T>>(_memcachedKey, _memcachedID, _dictItems, _context);
                }
            }

            return refreshed;
        }

        // manipulate cache
        public override bool RemoveFromCache()
        {
            // placeholder - in case more to do for remove
            return RefreshCache();
        }
    }
}
