using StrategicStudiesPlatform.Application.DTOs.Search;

namespace StrategicStudiesPlatform.Application.UseCaseInterface
{
    public interface ISearchService
    {
        Task<IEnumerable<SearchResultDto>> SearchAsync(string query);

    }
}
