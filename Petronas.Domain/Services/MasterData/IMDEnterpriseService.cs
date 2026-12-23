using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDEnterpriseService
    {
        Task<MDEnterpriseViewModel> GetAsync(GetByIdCommand request);
        Task<MDListEnterpriseIdViewModel> GetListEnterpriseByName(GetListEnterpriseByNameCommand request);
        Task<TreeNodeViewModel> GetEnterpriseTreeByEnterpriseId(GetMdEnterpriseTreeByEnterpriseCommand request);
        Task<TreeNodeViewModel> GetEnterpriseTreeForCurrentUser(GetMdEnterpriseTreeForCurrentUserCommand request);
        Task<PaginatedResult<MDEnterpriseViewModel>> SearchAsync(SearchCommand request);
        Task<bool> CreateAsync(CreateMDEnterpriseCommand request);
        Task<bool> UpdateAsync(UpdateMDEnterpriseCommand request);
        Task<bool> SyncEnterprise(List<MdEnterpriseSyncCommand> request);
        Task<bool> EnterpriseSubscriptionAsync(EventGridEnterpriseSubscriptionCommand request);
        Task<bool> EnterpriseIntegrationAsync(EnterpriseIntegrationCommand request);
        Task<List<KeyValueViewModel>> GetListEnterpriseChildrenByParentName(GetListEnterpriseChildrenByParentNameCommand request);
        Task<List<KeyValueViewModel>> GetListEnterpriseChildrenByParentId(GetListEnterpriseChildrenByParentIdCommand request);
        Task<List<KeyValueViewModel>> GetListEnterpriseByTypeMenuAsync(GetListEnterpriseByTypeMenuCommand request);
        Task<bool> UpdateEnterpriseByTypeMenuAsync(UpdateMDEnterpriseByTypeMenuCommand request);
    }
}