using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDOrganization;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDOrganizationService : BaseService, IMDOrganizationService
    {
        public MDOrganizationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {

        }
        public Task<bool> CreateAsync(CreateMDOrganizationCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDOrganizationCommand, bool>(request);
        }

        public Task<PaginatedResult<MDOrganizationViewModel>> SearchAsync(SearchMdOrganizationCommand request)
        {
            return commandProcessor.ProcessAsync<SearchMdOrganizationCommand, PaginatedResult<MDOrganizationViewModel>>(request);
        }

        public Task<GetMdOrganizationViewModel> GetAsync(GetOrganizationByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetOrganizationByIdCommand, GetMdOrganizationViewModel>(request);
        }
        public Task<bool> UpdateAsync(UpdateMdOrganizationCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMdOrganizationCommand, bool>(request);
        }
    }
}
