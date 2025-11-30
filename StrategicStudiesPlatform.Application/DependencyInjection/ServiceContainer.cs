using Microsoft.Extensions.DependencyInjection;
using StrategicStudiesPlatform.Application.Mapping;
using StrategicStudiesPlatform.Application.UseCaseImplementations;
using StrategicStudiesPlatform.Application.UseCaseInterface;

namespace StrategicStudiesPlatform.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationServices
            (this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));


            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IResearchService, ResearchService>();
            services.AddScoped<IAnalysisService, AnalysisService>();
            services.AddScoped<ISummaryService, SummaryService>();
            services.AddScoped<ITranslationService, TranslationService>();
            services.AddScoped<ISearchService, SearchService>();


            return services;
        }
    }
}
