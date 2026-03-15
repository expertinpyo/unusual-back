using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;
using unusual_backend.Infrastructure.Repos;

namespace unusual_backend.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services
            , IConfiguration config)
        {
            var cs = config.GetConnectionString("Default");

            services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(cs).UseSnakeCaseNamingConvention());

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDeckRepository, DeckRepository>();
            services.AddScoped<IWordRepository, WordRepository>();
            services.AddScoped<IStudyRecordRepository, StudyRecordRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();

            return services;
        }
    }
}
