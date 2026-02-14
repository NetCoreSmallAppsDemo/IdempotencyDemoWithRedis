
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using StackExchange.Redis;
using System.Security.Cryptography;

namespace IdempotencyDemoWithRedis
{
    /// <summary>
    /// 1. Idempotency-Key var mı?
    /// 2. Redis'te response var mı?
    /// → varsa dön
    /// 3.Redis SETNX ile lock al
    /// → alamazsa kısa bekle + tekrar kontrol
    /// 4. Controller çalışsın
    /// 5.Response Redis’e yaz(TTL ile)
    /// 6. Lock sil
    /// </summary>
    /// 
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect("localhost://7127"));
            

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
