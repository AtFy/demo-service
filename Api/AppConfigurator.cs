namespace Api;

public static class AppConfigurator
{
    public static WebApplication Configure()
    {
        var builder = WebApplication.CreateBuilder();

        // builder.Services.AddControllers();
        
        RegisterUseCases(builder);
        
        RegisterInfrastructure(builder);
        
        return builder.Build();
    }

    public static void RegisterUseCases(WebApplicationBuilder builder)
    {
        
    }

    public static void RegisterInfrastructure(WebApplicationBuilder builder)
    {
        
    }
}