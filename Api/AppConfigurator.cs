using Api.Configuration;
using Api.Exceptions;
using Application.Interfaces.Infrastructure.ExternalApi;
using Application.Interfaces.Infrastructure.MariaDB;
using Application.Interfaces.Infrastructure.Redis;
using Application.Interfaces.Infrastructure.UseCaseExecutors;
using Application.UseCases;
using Application.UseCases.Interfaces;
using Confluent.Kafka;
using Infrastructure.Dto.DtoMappers;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Infrastructure.ExternalApi;
using Infrastructure.ExternalApi.Interfaces;
using Infrastructure.Kafka;
using Infrastructure.Kafka.Interfaces;
using Infrastructure.MariaDB;
using Infrastructure.MariaDB.Interfaces;
using Infrastructure.MariaDB.Repositories;
using Infrastructure.Redis;
using Infrastructure.Services;
using Infrastructure.UseCaseExecutors;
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
            .RegisterUseCaseExecutor()
            .RegisterUseCases()
            .RegisterInfrastructure()
            .RegisterMappers();

        return builder.Build();
    }

    private static WebApplicationBuilder RegisterMappers(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IDtoMapper, DtoMapper>();

        return builder;
    }

    private static WebApplicationBuilder RegisterUseCaseExecutor(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IUseCaseExecutor, UseCaseExecutor>();

        return builder;
    }

    private static WebApplicationBuilder RegisterUseCases(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IConsumeRecordUseCase, ConsumeRecordUseCase>();

        builder.Services.AddScoped<ICancelBumpUseCase, CancelBumpUseCase>();

        builder.Services.AddScoped<ITryFindRecordUseCase, TryFindRecordUseCase>();
        builder.Services.AddScoped<ITryFindRedisRecordUseCase, TryFindRedisRecordUseCase>();
        builder.Services.AddScoped<ITryFindDatabaseRecordUseCase, TryFindDatabaseRecordUseCase>();

        builder.Services.AddScoped<IAddCacheRecordUseCase, AddCacheRecordUseCase>();

        return builder;
    }

    private static WebApplicationBuilder RegisterInfrastructure(this WebApplicationBuilder builder)
    {
        return builder
            .RegisterHttpClient()
            .RegisterMariaDb()
            .RegisterRedis()
            .RegisterServices()
            .RegisterApiClients()
            .RegisterKafkaClient();
    }


    private static WebApplicationBuilder RegisterHttpClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient(Options.DefaultName)
            .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                .WaitAndRetryAsync(5,
                    retryAttempt =>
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
        //MOCK: builder.Services.AddScoped<IRedisClient, MockRedisClient>();

        return builder;
    }

    private static WebApplicationBuilder RegisterApiClients(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<INewBumpCanvasApiClient, NewBumpCanvasApiClient>();
        builder.Services.AddScoped<INewBumpCanvasApiClientRequestProducer, NewBumpCanvasApiClientRequestProducer>();

        return builder;
    }

    private static WebApplicationBuilder RegisterServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddHostedService<KafkaConsumerService>();

        return builder;
    }

    private static WebApplicationBuilder RegisterKafkaClient(this WebApplicationBuilder builder)
    {
        var kafkaSettings = builder.Configuration.GetSection("Kafka").Get<KafkaSettings>()
                            ?? throw new ConfigurationException("Kafka");

        var producerConfig = new ConsumerConfig
        {
            BootstrapServers = kafkaSettings.BootstrapServers,
            GroupId = kafkaSettings.GroupId,
            AutoOffsetReset = kafkaSettings.AutoOffsetReset,
            EnableAutoCommit = kafkaSettings.EnableAutoCommit
        };

        var consumer = new ConsumerBuilder<Ignore, string>(producerConfig).Build();

        builder.Services.AddSingleton(consumer);

        builder.Services.AddSingleton<IKafkaConsumerClient<Ignore, string>, KafkaConsumerClient<Ignore, string>>();
        //MOCK: builder.Services.AddSingleton<IKafkaConsumerClient<Ignore, string>, MockKafkaConsumerClient>();

        return builder;
    }

    private static WebApplicationBuilder RegisterMariaDb(this WebApplicationBuilder builder)
    {
        var connectionString = GetDbConnectionString();

        builder.Services.AddDbContext<NewBumpContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        builder.Services.AddScoped<IDatabaseClient, DatabaseClient>();
        //MOCK: builder.Services.AddScoped<IDatabaseClient, MockDatabaseClient>();

        builder.Services.AddScoped<IChatRepository, ChatRepository>();

        return builder;
    }

    private static string GetDbConnectionString()
    {
        return Environment.GetEnvironmentVariable("NEW_BUMP_DATABASE", EnvironmentVariableTarget.User)
               ?? Environment.GetEnvironmentVariable("NEW_BUMP_DATABASE", EnvironmentVariableTarget.Process)
               ?? throw new ConfigurationException("ENV.NEW_BUMP_DATABASE");
    }
}