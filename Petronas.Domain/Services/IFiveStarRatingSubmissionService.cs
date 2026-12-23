using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IFiveStarRatingSubmissionService
    {
        Task<AppResult<bool>> CreateAsync(FiveStarRatingSubmissionCommand request);
        Task<AverageFiveStarRatingViewModel> GetAverageFiveStarRatingDonutChartAsync(AverageFiveStarRatingViewModelCommand request);
        Task<PaginatedResult<FiveStarRatingSubmissionViewModel>> SearchAverageFiveStarRatingAsync(SearchAverageFiveStarRatingViewModelCommand request);
        Task<FileDownloadViewModel> ExportAsync(SearchAverageFiveStarRatingViewModelCommand request);
    }
}
