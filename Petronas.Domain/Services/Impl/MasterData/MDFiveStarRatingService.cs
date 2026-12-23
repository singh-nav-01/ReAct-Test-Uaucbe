using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDFiveStarRatingService : BaseService, IMDFiveStarRatingService
    {
        public MDFiveStarRatingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDFiveStarRatingCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDFiveStarRatingCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDFiveStarRatingCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDFiveStarRatingCommand, bool>(request);
        }
        public Task<MDFiveStarRatingViewModel> GetByIdAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDFiveStarRatingViewModel>(request);
        }

        public Task<PaginatedResult<MDFiveStarRatingViewModel>> SearchAsync(SearchMDFiveStarRatingCommand request)
        {
            return commandProcessor.ProcessAsync<SearchMDFiveStarRatingCommand, PaginatedResult<MDFiveStarRatingViewModel>>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteMDFiveStarRatingByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteMDFiveStarRatingByIdCommand, bool>(request);
        }
    }
}
