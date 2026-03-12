// ──────────────────────────────────────────────────────────────────────
// File : CoreService/CoreService.Infrastructure/Cache/RedisCacheService.cs
// Role : Service
// ──────────────────────────────────────────────────────────────────────

using CoreService.Application.Interfaces.IServices;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CoreService.Infrastructure.Cache
{
    public class RedisCacheService(IDistributedCache cache) : IRedisCacheService
    {
        private static readonly TimeSpan DefaultExpiry = TimeSpan.FromMinutes(5);

        public async Task<T?> GetAsync<T>(string key)
        {
            var bytes = await cache.GetAsync(key);
            if (bytes is null) return default;
            return JsonSerializer.Deserialize<T>(bytes);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
            await cache.SetAsync(key, bytes, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry ?? DefaultExpiry
            });
        }

        public async Task RemoveAsync(string key)
        {
            await cache.RemoveAsync(key);
        }

        // Used to bust all cache keys for a specific tenant
        public async Task RemoveByPrefixAsync(string prefix)
        {
            // Note: IDistributedCache has no built-in prefix scan.
            // For production use Lua script via IConnectionMultiplexer.
            // For now this is a targeted invalidation hook — called explicitly
            // with exact keys, not a wildcard scan.
            await cache.RemoveAsync(prefix);
        }
    }
}