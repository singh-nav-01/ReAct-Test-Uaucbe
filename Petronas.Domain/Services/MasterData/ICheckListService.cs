using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface ICheckListService
    {
        Task<PaginatedResult<CheckListViewModel>> SearchAsync(SearchCommand request);
        Task<CheckListViewModel> GetAsync(GetByIdCommand request);
        Task<bool> CreateUpdateCheckListAsync(CreateUpdateCheckListCommand request);
        Task<PaginatedResult<CheckListViewModel>> SearchChildCheckListAsync(SearchChildCheckListCommand request);
        Task<bool> CreateUpdateChildCheckListAsync(CreateUpdateChildCheckListCommand request);

        Task<bool> ChecklistCloneAsync(ChecklistCloneCommand request);
        Task<bool> TriggerTypeLevelCheckListAsync(TriggerTypeLevelCheckListCommand request);
        Task<List<CheckListTreeNodeViewModel>> GetAllCheckListByEnterpriseId(GetAllCheckListByEnterpriseIdCommand request);
    }
}
