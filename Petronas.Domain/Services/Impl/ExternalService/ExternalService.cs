using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Domain.Commands.ExternalService;
using Petronas.Domain.Handlers.ExternalService;
using Petronas.Domain.Services.ExternalService;
using Petronas.Domain.ViewModel.ExternalService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.ExternalService
{
    public class ExternalService : BaseService, IExternalService
    {
        public ExternalService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {

        }

        public Task<MarsKpiModel> MarsKpiAsync(MarsKpiCommand command)
        {
            return commandProcessor.ProcessAsync<MarsKpiCommand, MarsKpiModel>(command);
        }
        public Task<List<AbrPotentialZetoViolationGroupItemModel>> AbrPotentialZetoViolationAsync(AbrPotentialZetoViolationCommand command)
        {
            return commandProcessor.ProcessAsync<AbrPotentialZetoViolationCommand, List<AbrPotentialZetoViolationGroupItemModel>>(command);
        }

        public Task<AppResult<List<AIIRADataModel>>> AIIRADataAsync(AIIRADataCommand command)
        {
            return commandProcessor.ProcessAsync<AIIRADataCommand, AppResult<List<AIIRADataModel>>>(command);
        }
        public Task<AppResult<ExternalActionItemResponse>> GetActionItems(ExternalActionItemCommand command)
        {
            return commandProcessor.ProcessAsync<ExternalActionItemCommand, AppResult<ExternalActionItemResponse>>(command);
        }
    }
}
