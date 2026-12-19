using BooksCrud.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BooksCrud.Api.Registrations;

public static class DBRegistration
{
    public static IServiceCollection ConfigureDB(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default topilmadi.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        return services;
    }
}