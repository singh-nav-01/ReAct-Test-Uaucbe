using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDActivity;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class ActivityService : BaseService, IActivityService
    {
        public ActivityService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<MDActivityViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDActivityViewModel>>(request);
        }

        public Task<MDActivityViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDActivityViewModel>(request);
        }

        public Task<bool> CreateUpdateActivityAsync(CreateUpdateActivityCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateActivityCommand, bool>(request);
        }

        public Task<bool> TriggerAddOthersActivityAsync(TriggerAddOthersActivityCommand request)
        {
            return commandProcessor.ProcessAsync<TriggerAddOthersActivityCommand, bool>(request);
        }

        public Task<List<KeyValueViewModel>> GetAllActivitiesByEnterpriseId(GetAllActivitiesByEnterpriseIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllActivitiesByEnterpriseIdCommand, List<KeyValueViewModel>>(request);
        }
    }
}
