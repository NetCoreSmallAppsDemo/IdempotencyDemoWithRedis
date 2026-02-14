using StackExchange.Redis;

namespace IdempotencyDemoWithRedis
{
    public class RedisIdempotencyStore 
        : IRedisIdempotencyStore
    {
        private readonly IDatabase _db;

        public RedisIdempotencyStore(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        /// <summary>
        ///     SET lock:key value NX PX 5000 mantığı
        /// </summary>
        /// <param name="key"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        public async Task<bool> AcquireAsyncLock(string key, TimeSpan expiry)
        {
            return await _db.StringSetAsync(
            $"lock:{key}",
            "1",
            expiry,
            When.NotExists);

        }

        public async Task<string>? GetAsync(string key)
        {
            return await _db.StringGetAsync(key, CommandFlags.None);
        }

        public async Task ReleaseLockAsync(string key)
        {
              await _db.KeyDeleteAsync($"lock:{key}");
        }

        public async Task SetAsync(string key, string value, TimeSpan ttl)
        {
            await _db.StringSetAsync(key, value, ttl);
        }
    }
}
