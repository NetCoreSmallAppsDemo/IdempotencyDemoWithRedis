namespace IdempotencyDemoWithRedis
{
    public interface IRedisIdempotencyStore
    {
        Task<string>? GetAsync(string key);
        Task SetAsync(string key, string value, TimeSpan ttl);

        Task<bool> AcquireAsyncLock(string key, TimeSpan expiry);
        Task<string> AcquireAsyncLockWithLua(string key, TimeSpan expiry);

        Task ReleaseLockAsync(string key);

        Task ReleaseLockAsyncWithLua(string key, string lockValue);
    }
}
