using Petronas.Core.ViewModel;
using Petronas.Domain.Commands.ExternalService;
using Petronas.Domain.Handlers.ExternalService;
using Petronas.Domain.ViewModel.ExternalService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.ExternalService
{
    public interface IExternalService
    {
        Task<MarsKpiModel> MarsKpiAsync(MarsKpiCommand command);

        Task<List<AbrPotentialZetoViolationGroupItemModel>> AbrPotentialZetoViolationAsync(
            AbrPotentialZetoViolationCommand command);
        Task<AppResult<List<AIIRADataModel>>> AIIRADataAsync(AIIRADataCommand command);
        Task<AppResult<ExternalActionItemResponse>> GetActionItems(ExternalActionItemCommand command);
    }
}
