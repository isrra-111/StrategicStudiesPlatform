
using StrategicStudiesPlatform.Application.DTOs.Search;
using StrategicStudiesPlatform.Application.UseCaseInterface;
using StrategicStudiesPlatform.Domain.RepositoryInterface;

namespace StrategicStudiesPlatform.Application.UseCaseImplementations
{
    public class SearchService : ISearchService
    {
        private readonly IResearchRepository _researchRepo;
        private readonly IReportRepository _reportRepo;
        private readonly IAnalysisRepository _analysisRepo;
        private readonly ISummaryRepository _summaryRepo;
        private readonly ITranslationRepository _translationRepo;

        public SearchService(
            IResearchRepository researchRepo,
            IReportRepository reportRepo,
            IAnalysisRepository analysisRepo,
            ISummaryRepository summaryRepo,
            ITranslationRepository translationRepo)
        {
            _researchRepo = researchRepo;
            _reportRepo = reportRepo;
            _analysisRepo = analysisRepo;
            _summaryRepo = summaryRepo;
            _translationRepo = translationRepo;
        }

        public async Task<IEnumerable<SearchResultDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Enumerable.Empty<SearchResultDto>();

            query = query.Trim().ToLower();
            DateTime parsedDate;
            bool isDate = DateTime.TryParse(query, out parsedDate);

            // ===== Research =====
            var researchResults = (await _researchRepo.GetAllAsync())
                .Where(r =>
                    (!string.IsNullOrEmpty(r.Title) && r.Title.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Summary) && r.Summary.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Content) && r.Content.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Keywords) && r.Keywords.ToLower().Contains(query)) ||
                    (isDate && r.PublishedAt.Date == parsedDate.Date)
                )
                .Select(r => new SearchResultDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Type = "Research",
                    Summary = r.Summary,
                    ContributorName = r.Contributor.Name,
                    CategoryName = r.Category.Name,
                    FileUrl = r.FileUrl,
                    PublishedAt = r.PublishedAt,
                    ViewCount = r.ViewCount
                });

            // ===== Report =====
            var reportResults = (await _reportRepo.GetAllAsync())
                .Where(r =>
                    (!string.IsNullOrEmpty(r.Title) && r.Title.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Summary) && r.Summary.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(r.Content) && r.Content.ToLower().Contains(query)) ||
                    (isDate && r.PublishedAt.Date == parsedDate.Date)
                )
                .Select(r => new SearchResultDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Type = "Report",
                    Summary = r.Summary,
                    ContributorName = r.Contributor.Name,
                    CategoryName = r.Category.Name,
                    FileUrl = r.FileUrl,
                    PublishedAt = r.PublishedAt,
                    ViewCount = r.ViewCount
                });

            // ===== Analysis =====
            var analysisResults = (await _analysisRepo.GetAllAsync())
                .Where(a =>
                    (!string.IsNullOrEmpty(a.Title) && a.Title.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(a.Summary) && a.Summary.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(a.Content) && a.Content.ToLower().Contains(query)) ||
                    (isDate && a.PublishedAt.Date == parsedDate.Date)
                )
                .Select(a => new SearchResultDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Type = "Analysis",
                    Summary = a.Summary,
                    ContributorName = a.Contributor.Name,
                    CategoryName = a.Category.Name,
                    FileUrl = null,
                    PublishedAt = a.PublishedAt,
                    ViewCount = a.ViewCount
                });

            // ===== Summary =====
            var summaryResults = (await _summaryRepo.GetAllAsync())
                .Where(s =>
                    (!string.IsNullOrEmpty(s.Title) && s.Title.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(s.SummaryText) && s.SummaryText.ToLower().Contains(query)) ||
                    (isDate && s.PublishedAt.Date == parsedDate.Date)
                )
                .Select(s => new SearchResultDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Type = "Summary",
                    Summary = s.SummaryText,
                    ContributorName = s.Contributor.Name,
                    CategoryName = s.Category.Name,
                    FileUrl = null,
                    PublishedAt = s.PublishedAt,
                    ViewCount = s.ViewCount
                });

            // ===== Translation =====
            var translationResults = (await _translationRepo.GetAllAsync())
                .Where(t =>
                    (!string.IsNullOrEmpty(t.OriginalTitle) && t.OriginalTitle.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(t.TranslatedTitle) && t.TranslatedTitle.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(t.Content) && t.Content.ToLower().Contains(query)) ||
                    (isDate && t.CreatedAt.Date == parsedDate.Date)
                )
                .Select(t => new SearchResultDto
                {
                    Id = t.Id,
                    Title = t.TranslatedTitle,
                    Type = "Translation",
                    Summary = null,
                    ContributorName = t.Contributor.Name,
                    CategoryName = t.Category.Name,
                    FileUrl = null,
                    PublishedAt = t.CreatedAt,
                    ViewCount = t.ViewCount
                });

            return researchResults
                .Concat(reportResults)
                .Concat(analysisResults)
                .Concat(summaryResults)
                .Concat(translationResults)
                .OrderByDescending(r => r.PublishedAt)
                .ToList();
        }
    }
}
