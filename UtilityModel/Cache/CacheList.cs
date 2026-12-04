using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class CacheList<T> : CacheObject<T>
    {
        private List<T>? _lstItems = null;

        protected CacheList()
            : base()
        {
        }

        public CacheList(string memcachedKey, ILambdaContext context)
          : base(memcachedKey, context)
        {
            _lstItems = new List<T>();
        }

        public CacheList(string memcachedKey, List<T> listItems, ILambdaContext context)
            : base(memcachedKey, context)
        {
            _lstItems = listItems;
        }

        public CacheList(string memcachedKey, string memcachedID, ILambdaContext context)
            : base(memcachedKey, memcachedID, context)
        {
            _lstItems = new List<T>();
        }

        public CacheList(string memcachedKey, string memcachedID, List<T> listItems, ILambdaContext context)
            : base(memcachedKey, memcachedID, context)
        {
            _lstItems = listItems;
        }

        public List<T>? List
        {
            get { return _lstItems; }
        }

        public void AddItem(T item)
        {
            if (_lstItems != null)
            {
                _lstItems.Add(item);
            }
        }

        public void AddItems(List<T> items)
        {
            if (_lstItems != null)
            {
                _lstItems.AddRange(items);
            }
        }

        public T? GetItem(
            Predicate<T> match)
        {
            ArgumentNullException.ThrowIfNull(match);

            if (_lstItems == null)
            {
                return default;
            }

            return _lstItems.Find(match);
        }

        public void UpdateItem(Predicate<T> match, T item)
        {
            if (_lstItems != null)
            { 
            int index = _lstItems.FindIndex(match);
            if (index != -1)
            {
                _lstItems[index] = item;
            }
            }
        }

        public void DeleteItem(Predicate<T> match)
        {
            if (_lstItems != null)
            {
                int index = _lstItems.FindIndex(match);
                if (index != -1)
                {
                    _lstItems.RemoveAt(index);
                }
            }
        }

        // manipulate cache
        public override bool AddToCache()
        {
            return RefreshCache();
        }

        // manipulate cache
        public override bool RefreshCache()
        {
            bool refreshed = false;

            if (FormatValue.NotEmptyValue(_memcachedKey) && FormatValue.EmptyValue(_memcachedID))
            {
                string keyValue = MemcachedOperation.Get(_memcachedKey);

                if (FormatValue.NotEmptyValue(keyValue))
                {
                    refreshed = MemcachedOperation.Update(_memcachedKey, JsonConvert.SerializeObject(_lstItems));
                }
                else
                {
                    refreshed = MemcachedOperation.Add(_memcachedKey, JsonConvert.SerializeObject(_lstItems));
                }
            }

            if (FormatValue.NotEmptyValue(_memcachedKey) && FormatValue.NotEmptyValue(_memcachedID))
            {
                List<T>? cacheLst = MemcachedStore.GetItem<List<T>>(_memcachedKey, _memcachedID, _context);

                if (cacheLst != null)
                {
                    refreshed = MemcachedStore.UpdateItem<List<T>>(_memcachedKey, _memcachedID, _lstItems, _context);
                }
                else
                {
                    refreshed = MemcachedStore.AddItem<List<T>>(_memcachedKey, _memcachedID, _lstItems, _context);
                }
            }

            return refreshed;
        }

        // manipulate cache
        public override bool RemoveFromCache()
        {
            return RefreshCache();
        }
    }
}
