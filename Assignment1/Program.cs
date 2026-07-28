using Assignment1.Services;

namespace Assignment1;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var jsonPlaceholderBaseUrl = builder.Configuration["ExternalApis:JsonPlaceholder"]
            ?? throw new InvalidOperationException("ExternalApis:JsonPlaceholder is not configured.");

        builder.Services.AddHttpClient<IPostService, PostService>(client =>
        {
            client.BaseAddress = new Uri(jsonPlaceholderBaseUrl);
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
