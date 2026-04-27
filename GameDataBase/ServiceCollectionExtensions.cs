using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GameDataBase.Repositories;

namespace GameDataBase;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGameDataBase(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection("Database"));

        var options = configuration.GetSection("Database").Get<DatabaseOptions>() ?? new DatabaseOptions();
        if (!options.Enabled)
        {
            return services;
        }

        services.AddDbContextPool<GameDbContext>(db =>
        {
            db.UseNpgsql(options.ConnectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure(5);
            });
        });

        services.AddScoped<IAccountRepository, AccountRepository>();

        if (options.AutoMigrate)
        {
            services.AddHostedService<GameDbAutoMigrateHostedService>();
        }

        return services;
    }
}

