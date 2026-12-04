using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public abstract class CacheObject<T>
    {
        protected ILambdaContext? _context = null;
        protected string _memcachedKey = "";
        protected string _memcachedID = "";

        protected CacheObject()
        {
        }

        public CacheObject(string memcachedKey, ILambdaContext context)
        {
            _context = context;
            _memcachedKey = memcachedKey;
        }

        public CacheObject(string memcachedKey, string memcachedID, ILambdaContext context)
        {
            _context = context;
         
            _memcachedKey = memcachedKey;
            _memcachedID = memcachedID;
        }

        public string GetCacheKey() { return _memcachedKey; }

        public string GetCacheID() { return _memcachedID; }

        public abstract bool AddToCache();

        public abstract bool RemoveFromCache();

        public abstract bool RefreshCache();
    }
}
