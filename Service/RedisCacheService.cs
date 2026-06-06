using System.Text.Json;
using DeliveryManagementSystem.Interface;
using Microsoft.Extensions.Caching.Distributed;

namespace MovieRatingAPI.Services
{
    /// <summary>
    /// Implements Redis-based caching for frequently used application data.
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(
            IDistributedCache cache)
        {
            _cache = cache;
        }

        // =========================
        // GET
        // =========================
        public async Task<T?> GetData<T>(
            string key)
        {
            var cachedData =
                await _cache.GetStringAsync(key);

            if (string.IsNullOrEmpty(cachedData))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(
                cachedData);
        }

        // public async Task<T?> GetById<T>(string key)
        // {
          

        //     var value = await _cache.GetStringAsync(key);

        //     if (string.IsNullOrEmpty(value))
        //     {
        //         return default;
        //     }

        //     return JsonSerializer.Deserialize<T>(value);
        // }
        // =========================
        // SET
        // =========================
        public async Task SetData<T>(
            string key,
            T data,
            TimeSpan expiration)
        {
            var options =
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        expiration
                };

            var jsonData =
                JsonSerializer.Serialize(data);

            await _cache.SetStringAsync(
                key,
                jsonData,
                options);
        }

        // =========================
        // REMOVE
        // =========================
        public async Task RemoveData(
            string key)
        {
            await _cache.RemoveAsync(key);
        }
    }
}