using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDActivity;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IActivityService
    {
        Task<PaginatedResult<MDActivityViewModel>> SearchAsync(SearchCommand request);
        Task<MDActivityViewModel> GetAsync(GetByIdCommand request);
        Task<bool> CreateUpdateActivityAsync(CreateUpdateActivityCommand request);

        Task<bool> TriggerAddOthersActivityAsync(TriggerAddOthersActivityCommand request);

        Task<List<KeyValueViewModel>> GetAllActivitiesByEnterpriseId(GetAllActivitiesByEnterpriseIdCommand command);
    }
}
