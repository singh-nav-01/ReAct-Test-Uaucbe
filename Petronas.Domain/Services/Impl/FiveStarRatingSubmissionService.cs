using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class FiveStarRatingSubmissionService : BaseService, IFiveStarRatingSubmissionService
    {
        public FiveStarRatingSubmissionService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<AppResult<bool>> CreateAsync(FiveStarRatingSubmissionCommand request)
        {
            return commandProcessor.ProcessAsync<FiveStarRatingSubmissionCommand, AppResult<bool>>(request);
        }
        public Task<AverageFiveStarRatingViewModel> GetAverageFiveStarRatingDonutChartAsync(AverageFiveStarRatingViewModelCommand request)
        {
            return commandProcessor.ProcessAsync<AverageFiveStarRatingViewModelCommand, AverageFiveStarRatingViewModel>(request);
        }

        public Task<PaginatedResult<FiveStarRatingSubmissionViewModel>> SearchAverageFiveStarRatingAsync(SearchAverageFiveStarRatingViewModelCommand request)
        {
            return commandProcessor.ProcessAsync<SearchAverageFiveStarRatingViewModelCommand, PaginatedResult<FiveStarRatingSubmissionViewModel>>(request);

        }
        public async Task<FileDownloadViewModel> ExportAsync(SearchAverageFiveStarRatingViewModelCommand command)
        {
            command.IsExport = true;
            var searchResult = await commandProcessor.ProcessAsync<SearchAverageFiveStarRatingViewModelCommand, PaginatedResult<FiveStarRatingSubmissionViewModel>>(command);
            return await commandProcessor.ProcessAsync<ExportFiveStarRatingCommand, FileDownloadViewModel>(new ExportFiveStarRatingCommand { Items = searchResult.Items.ToList() });
        }
    }
}
