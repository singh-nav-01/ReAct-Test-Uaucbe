using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDTypeOfEmergencyResponseService : BaseService, IMDTypeOfEmergencyResponseService
    {
        public MDTypeOfEmergencyResponseService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateTypeOfEmergencyResponseCommand request)
        {
            return commandProcessor.ProcessAsync<CreateTypeOfEmergencyResponseCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdateTypeOfEmergencyResponseCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateTypeOfEmergencyResponseCommand, bool>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteTypeOfEmergencyResponseByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteTypeOfEmergencyResponseByIdCommand, bool>(request);
        }

        public Task<MDTypeOfEmergencyResponseViewModel> GetByIdAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDTypeOfEmergencyResponseViewModel>(request);
        }

        public Task<PaginatedResult<MDTypeOfEmergencyResponseViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDTypeOfEmergencyResponseViewModel>>(request);
        }
    }
}
