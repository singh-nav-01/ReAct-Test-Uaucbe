using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class MDFiveStarTenantService : BaseService, IMDFiveStarTenantService
    {
        public MDFiveStarTenantService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDFiveStarTenantCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDFiveStarTenantCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDFiveStarTenantCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDFiveStarTenantCommand, bool>(request);
        }
        public Task<MDFiveStarTenantViewModel> GetByIdAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDFiveStarTenantViewModel>(request);
        }

        public Task<PaginatedResult<MDFiveStarTenantViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDFiveStarTenantViewModel>>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteMDFiveStarTenantByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteMDFiveStarTenantByIdCommand, bool>(request);
        }
    }
}
