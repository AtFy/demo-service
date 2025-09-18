namespace Api;

public static class Program
{
    public static void Main()
    {
        var app = AppConfigurator.Configure();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseCors();

        // app.MapControllers();

        app.Run();
    }
}