
using AutoMapper;
using StrategicStudiesPlatform.Application.DTOs.AnalysisDTOs;
using StrategicStudiesPlatform.Application.DTOs.CategoryDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContactUsDTOs;
using StrategicStudiesPlatform.Application.DTOs.ContributorDTOs;
using StrategicStudiesPlatform.Application.DTOs.ReportDTOs;
using StrategicStudiesPlatform.Application.DTOs.ResearchDto;
using StrategicStudiesPlatform.Application.DTOs.SummaryDTOs;
using StrategicStudiesPlatform.Application.DTOs.TranslationDTOs;
using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Application.Mapping
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            // ===========================
            // Category
            // ===========================
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryUpdateDto, Category>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Category, CategoryReadDto>();


            // ===========================
            // Contributor
            // ===========================
            CreateMap<ContributorCreateDto, Contributor>();
            CreateMap<ContributorUpdateDto, Contributor>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Contributor, ContributorReadDto>();

            // ===========================
            // ContactUs
            // ===========================
            CreateMap<ContactUsCreateDto, ContactUs>();
            CreateMap<ContactUs, ContactUsReadDto>();


            // ===========================
            // Research
            // ===========================
            CreateMap<ResearchCreateDto, Research>();
            CreateMap<ResearchUpdateDto, Research>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Research, ResearchReadDto>()
                .ForMember(dest => dest.Contributor, opt => opt.MapFrom(src => src.Contributor))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));

            // ===========================
            // Report
            // ===========================
            CreateMap<ReportCreateDto, Report>();
            CreateMap<ReportUpdateDto, Report>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Report, ReportReadDto>()
                .ForMember(dest => dest.Contributor, opt => opt.MapFrom(src => src.Contributor))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));

            // ===========================
            // Analysis
            // ===========================
            CreateMap<AnalysisCreateDto, Analysis>();
            CreateMap<AnalysisUpdateDto, Analysis>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Analysis, AnalysisReadDto>()
                .ForMember(dest => dest.Contributor, opt => opt.MapFrom(src => src.Contributor))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));


            // ===========================
            // Translation
            // ===========================
            CreateMap<TranslationCreateDto, Translation>();
            CreateMap<TranslationUpdateDto, Translation>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Translation, TranslationReadDto>()
                .ForMember(dest => dest.Contributor, opt => opt.MapFrom(src => src.Contributor))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));

            // ===========================
            // Summary
            // ===========================
            CreateMap<SummaryCreateDto, Summary>();
            CreateMap<SummaryUpdateDto, Summary>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Summary, SummaryReadDto>()
                .ForMember(dest => dest.Contributor, opt => opt.MapFrom(src => src.Contributor))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category));
        }
    }
}
