using Amazon.Lambda.Core;
using Enyim.Caching;
using Enyim.Caching.Configuration;
using Enyim.Caching.Memcached;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class MemcachedOperation : IDisposable
    {
        private const string MEMCACHED_ENDPOINT = "memcached-share.3ymbhx.cfg.use1.cache.amazonaws.com";
        private const int MEMCACHED_PORT = 11211;
        private const int DEFAULT_EXPIRES_IN_HOURS = 72;

        private static MemcachedClient? _client;
        private static readonly object? _lock = new();

        public MemcachedOperation(ILambdaContext context)
        {
        }

        ~MemcachedOperation()
        {
            Dispose();
        }

        private static MemcachedClient CreateClient()
        {
            var loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });

            var config = new MemcachedClientConfiguration(loggerFactory, new MemcachedClientOptions());
            config.AddServer(MEMCACHED_ENDPOINT, MEMCACHED_PORT);

            return new MemcachedClient(loggerFactory, config);
        }

        protected static MemcachedClient? Client
        {
            get
            {
                if (_client == null)
                {
                    if (_lock != null)
                    {
                        lock (_lock)
                        {
                            if (_client == null)
                            {
                                _client = CreateClient();
                            }
                        }
                    }
                }

                return _client;
            }
        }

        private static DateTime NormalizeUtc(DateTime expireAtUtc)
        {
            return expireAtUtc.Kind == DateTimeKind.Utc
                ? expireAtUtc
                : expireAtUtc.ToUniversalTime();
        }

        // =========================
        // ADD
        // =========================

        public static bool Add(string key, string value)
        {
            return Add(key, value, DateTime.UtcNow.AddHours(DEFAULT_EXPIRES_IN_HOURS));
        }

        public static bool Add(string key, string value, int expiresInNumHours)
        {
            if (expiresInNumHours <= 0)
                expiresInNumHours = DEFAULT_EXPIRES_IN_HOURS;

            return Add(key, value, DateTime.UtcNow.AddHours(expiresInNumHours));
        }

        public static bool Add(string key, string value, TimeSpan expireSpan)
        {
            if (expireSpan <= TimeSpan.Zero)
                expireSpan = TimeSpan.FromHours(DEFAULT_EXPIRES_IN_HOURS);

            if (Client == null)
            {
                return false;
            }

            return Client.Store(StoreMode.Set, key, value, expireSpan);
        }

        public static bool Add(string key, string value, DateTime expireAtUtc)
        {
            if (Client == null)
            {
                return false;
            }
            return Client.Store(StoreMode.Set, key, value, NormalizeUtc(expireAtUtc));
        }

        public static Task<bool> AddAsync(string key, string value)
        {
            return AddAsync(key, value, DateTime.UtcNow.AddHours(DEFAULT_EXPIRES_IN_HOURS));
        }

        public static Task<bool> AddAsync(string key, string value, int expiresInNumHours)
        {
            if (expiresInNumHours <= 0)
                expiresInNumHours = DEFAULT_EXPIRES_IN_HOURS;

            return AddAsync(key, value, DateTime.UtcNow.AddHours(expiresInNumHours));
        }

        public static Task<bool> AddAsync(string key, string value, TimeSpan expireSpan)
        {
            if (expireSpan <= TimeSpan.Zero)
                expireSpan = TimeSpan.FromHours(DEFAULT_EXPIRES_IN_HOURS);

            if (Client == null)
            {
                return Task.FromResult(false);
            }

            return Client.StoreAsync(StoreMode.Set, key, value, expireSpan);
        }

        public static Task<bool> AddAsync(string key, string value, DateTime expireAtUtc)
        {
            if (Client == null)
            {
                return Task.FromResult(false);
            }

            return Client.StoreAsync(StoreMode.Set, key, value, NormalizeUtc(expireAtUtc));
        }

        // =========================
        // GET
        // =========================

        public static string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            try
            {
                if (Client == null)
                {
                    return "";
                }

                var value = Client.Get<string>(key);
                return value ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public static async Task<string> GetAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            try
            {
                if (Client == null)
                {
                    return "";
                }

                var result = await Client.GetAsync<string>(key);

                if (result == null || !result.Success)
                    return string.Empty;

                return result.Value ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        // =========================
        // DELETE
        // =========================

        public static bool Delete(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return false;

            if (Client == null)
            {
                return false;
            }
            return Client.Remove(key);
        }

        public static Task<bool> DeleteAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return Task.FromResult(false);

            if (Client == null)
            {
                return Task.FromResult(false);
            }

            return Client.RemoveAsync(key);
        }

        // =========================
        // UPDATE
        // =========================

        public static bool Update(string key, string value)
        {
            return Update(key, value, DateTime.UtcNow.AddHours(DEFAULT_EXPIRES_IN_HOURS));
        }

        public static bool Update(string key, string value, int expiresInNumHours)
        {
            if (expiresInNumHours <= 0)
                expiresInNumHours = DEFAULT_EXPIRES_IN_HOURS;

            return Update(key, value, DateTime.UtcNow.AddHours(expiresInNumHours));
        }

        public static bool Update(string key, string value, TimeSpan expireSpan)
        {
            if (expireSpan <= TimeSpan.Zero)
                expireSpan = TimeSpan.FromHours(DEFAULT_EXPIRES_IN_HOURS);

            if (Client == null)
            {
                return false;
            }
            return Client.Store(StoreMode.Replace, key, value, expireSpan);
        }

        public static bool Update(string key, string value, DateTime expireAtUtc)
        {
            if (Client == null)
            {
                return false;
            }
            return Client.Store(StoreMode.Replace, key, value, NormalizeUtc(expireAtUtc));
        }

        public static Task<bool> UpdateAsync(string key, string value)
        {
            return UpdateAsync(key, value, DateTime.UtcNow.AddHours(DEFAULT_EXPIRES_IN_HOURS));
        }

        public static Task<bool> UpdateAsync(string key, string value, int expiresInNumHours)
        {
            if (expiresInNumHours <= 0)
                expiresInNumHours = DEFAULT_EXPIRES_IN_HOURS;

            return UpdateAsync(key, value, DateTime.UtcNow.AddHours(expiresInNumHours));
        }

        public static Task<bool> UpdateAsync(string key, string value, TimeSpan expireSpan)
        {
            if (expireSpan <= TimeSpan.Zero)
                expireSpan = TimeSpan.FromHours(DEFAULT_EXPIRES_IN_HOURS);

            if (Client == null)
            {
                return Task.FromResult(false);
            }
            return Client.StoreAsync(StoreMode.Replace, key, value, expireSpan);
        }

        public static Task<bool> UpdateAsync(string key, string value, DateTime expireAtUtc)
        {
            if (Client == null)
            {
                return Task.FromResult(false);
            }
            return Client.StoreAsync(StoreMode.Replace, key, value, NormalizeUtc(expireAtUtc));
        }

        // =========================
        // ADMIN
        // =========================

        public static void FlushAll()
        {
            if (Client == null)
            {
                return;
            }

            Client.FlushAll();
        }

        public static Task FlushAllAsync()
        {
            if (Client == null)
            {
                return Task.FromResult(true);
            }

            return Client.FlushAllAsync();
        }

        public void Dispose()
        {
            if (_client != null)
            {
                if (_lock != null)
                {
                    lock (_lock)
                    {
                        if (_client != null)
                        {
                            _client.Dispose();
                            _client = null;
                        }
                    }
                }
            }
        }
    }
}