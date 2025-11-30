
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StrategicStudiesPlatform.Domain.Interfaces;
using StrategicStudiesPlatform.Domain.RepositoryInterface;
using StrategicStudiesPlatform.Infarstructure.DatabaseContext;
using StrategicStudiesPlatform.Infarstructure.RepositoryImplementation;
using StrategicStudiesPlatform.Infarstructure.Services;

namespace StrategicStudiesPlatform.Infarstructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureServices
            (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IResearchRepository, ResearchRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IAnalysisRepository, AnalysisRepository>();
            services.AddScoped<ISummaryRepository, SummaryRepository>();
            services.AddScoped<ITranslationRepository, TranslationRepository>();
            services.AddScoped<IFileService, FileService>();

            return services;
        }
    }
}
