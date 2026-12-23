using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class CheckListService : BaseService, ICheckListService
    {
        public CheckListService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<CheckListViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<CheckListViewModel>>(request);
        }

        public Task<CheckListViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, CheckListViewModel>(request);
        }

        public Task<bool> CreateUpdateCheckListAsync(CreateUpdateCheckListCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateCheckListCommand, bool>(request);
        }

        public Task<PaginatedResult<CheckListViewModel>> SearchChildCheckListAsync(SearchChildCheckListCommand request)
        {
            return commandProcessor.ProcessAsync<SearchChildCheckListCommand, PaginatedResult<CheckListViewModel>>(request);
        }

        public Task<bool> CreateUpdateChildCheckListAsync(CreateUpdateChildCheckListCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateChildCheckListCommand, bool>(request);
        }

        public Task<bool> ChecklistCloneAsync(ChecklistCloneCommand request)
        {
            return commandProcessor.ProcessAsync<ChecklistCloneCommand, bool>(request);
        }

        public Task<bool> TriggerTypeLevelCheckListAsync(TriggerTypeLevelCheckListCommand request)
        {
            return commandProcessor.ProcessAsync<TriggerTypeLevelCheckListCommand, bool>(request);
        }

        public Task<List<CheckListTreeNodeViewModel>> GetAllCheckListByEnterpriseId(GetAllCheckListByEnterpriseIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllCheckListByEnterpriseIdCommand, List<CheckListTreeNodeViewModel>>(request);
        }
    }
}
