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

        /// <summary>
        ///    Lua script ile atomik yaparız.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        public async Task<string> AcquireAsyncLockWithLua(string key, TimeSpan expiry)
        {
            var lockKey = $"lock:{key}";
            var lockValue = Guid.NewGuid().ToString();

            var acquired = await _db.StringSetAsync
                (lockKey, lockValue, expiry, When.NotExists
                );

            return acquired ? lockValue : null;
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

        // Lua script
        private const string UnlockScript = @"
                                             if redis.call('GET', KEYS[1]) == ARGV[1] then
                                                return redis.call('DEL', KEYS[1])
                                                else
                                                return 0
                                             end";

       
        public async Task ReleaseLockAsyncWithLua(string key, string lockValue)
        {
            var lockKey = $"lock:{key}";

            await _db.ScriptEvaluateAsync(
                UnlockScript,
                new RedisKey[] { lockKey },
                new RedisValue[] { lockValue });
        }
    }
}
