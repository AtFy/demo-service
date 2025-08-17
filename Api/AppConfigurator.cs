using Application.Interfaces.Infrastructure.MariaDB;
using Application.Interfaces.Infrastructure.Redis;
using Infrastructure;
using Infrastructure.MariaDB;
using Infrastructure.MariaDB.Repositories;
using Infrastructure.Redis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;

namespace Api;

public static class AppConfigurator
{
    public static WebApplication Configure()
    {
        var builder = WebApplication.CreateBuilder();

        // builder.Services.AddControllers();
        
        builder
            .RegisterUseCases()
            .RegisterInfrastructure();
        
        return builder.Build();
    }

    private static WebApplicationBuilder RegisterUseCases(this WebApplicationBuilder builder) => builder;

    private static WebApplicationBuilder RegisterInfrastructure(this WebApplicationBuilder builder) => builder
        .RegisterHttpClient()
        .RegisterMariaDb()
        .RegisterRedis();
    

    private static WebApplicationBuilder RegisterHttpClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient(Options.DefaultName)
            .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                .WaitAndRetryAsync(retryCount: 5, 
                    sleepDurationProvider: (retryAttempt ) => 
                        // Makes pause 5 sec longer on every retry attempt.
                        TimeSpan.FromSeconds(retryAttempt) + TimeSpan.FromSeconds(5))) 
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
                //handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                return handler;
            });

        return builder;
    }

    private static WebApplicationBuilder RegisterRedis(this WebApplicationBuilder builder)
    {
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = builder.Configuration.GetConnectionString("Redis");
        });

        builder.Services.AddScoped<IRedisClient, RedisClient>();

        return builder;
    }

    private static WebApplicationBuilder RegisterMariaDb(this WebApplicationBuilder builder)
    {
        var connectionString = GetDbConnectionString();
        
        builder.Services.AddDbContext<NewBumpContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        builder.Services.AddScoped<IDatabaseClient, DatabaseClient>();
        
        builder.Services.AddScoped<IChatRepository, ChatRepository>();

        return builder;
    }

    private static string GetDbConnectionString() =>
        Environment.GetEnvironmentVariable("", EnvironmentVariableTarget.User)
        ?? Environment.GetEnvironmentVariable("", EnvironmentVariableTarget.Process)
        ?? throw new Exception(); // TODO: Implemetation.
}