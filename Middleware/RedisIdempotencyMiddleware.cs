using System.Diagnostics;
using System.Net;

namespace IdempotencyDemoWithRedis.Middleware
{
    public class RedisIdempotencyMiddleware
    {
        private readonly ILogger<RedisIdempotencyMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private readonly RequestDelegate _requestDelegate;

        public RedisIdempotencyMiddleware(RequestDelegate requestDelegate)
        {
            this._requestDelegate = requestDelegate;
        }


        public async Task InvokeAsync(HttpContext context,
                                     IRedisIdempotencyStore store)
        {

            if (!HttpMethods.IsPost(context.Request.Method) ||
                !context.Request.Headers.TryGetValue("X-Idempotency-Key", out var key))
            {
                await _requestDelegate(context);
                return;
            }


            var requestId = context.TraceIdentifier;
            var activityId = Activity.Current?.Id;
            var traceId = Activity.Current?.TraceId;


            var idempotencyKey = key;

            // 1 Cache kontrol

            var cached = await store.GetAsync(idempotencyKey);
            if (cached is not null)
            {
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(cached);
                return;
            }

            // 2 Lock al
            var lockValue = await store.AcquireAsyncLockWithLua(
                                        idempotencyKey,
                                        TimeSpan.FromSeconds(10));

            if (lockValue is null)
            {
                // kısa bekleme ve tekrar cache kontrol
                await Task.Delay(200); // 200ms

                cached = await store.GetAsync(idempotencyKey);

                if (cached is not null)
                {
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(cached);
                    return;
                }

                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                await context.Response.WriteAsync("Duplicate request in progress");
                return;
            }

            // 3 --> Response capture
            var originalBody = context.Response.Body;

            await using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            await _requestDelegate(context);

            memoryStream.Position = 0;
            var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

            // 4 --> Başarılı ise cache yaz
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                await store.SetAsync(idempotencyKey,
                                     responseBody,
                                     TimeSpan.FromHours(24));
            }

            // stream'i geri sar
            memoryStream.Position = 0;

            // önce body'yi geri koy
            context.Response.Body = originalBody;

            // sonra client'a yaz
            await memoryStream.CopyToAsync(originalBody);

            // 5 --> Lock bırak
            await store.ReleaseLockAsyncWithLua(idempotencyKey,lockValue);
        }
    }
}
