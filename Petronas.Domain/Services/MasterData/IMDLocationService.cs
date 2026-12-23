using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDLocationService
    {
        Task<MdLocationViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<MdLocationViewModel>> SearchAsync(SearchCommand request);
        Task<bool> CreateUpdateAsync(CreateUpdateMDLocationCommand request);
        Task<bool> ChangeOrder(ChangeOrderMdLocationCommand request);
        Task<IEnumerable<KeyValueViewModel>> SearchAsyncByType(SearchMDLocationByTypeCommand request);
        Task<LocationMinimumTreeNodeViewModel> GetLocationTreeAsyncByEnterprise(GetLocationTreeByEnterpriseCommand request);

        Task<LocationMinimumTreeNodeWithEndorserViewModel> GetLocationTreeWithEndorserByEnterprise(GetLocationTreeByEnterpriseCommand request);
        Task<TreeNodeViewModel> GetLocationTreeAsyncByEnterpriseForUAUC(GetLocationTreeByEnterpriseForUaucCommand request);
        Task<TreeNodeViewModel> GetLocationTreeAsyncByEnterpriseAndRecordId(GetLocationTreeByEnterpriseAndRecordIdCommand request);
        Task<bool> LocationDateTimeJobAsync(LocationDateTimeJobCommand request);

        Task<LocationMinimumTreeNodeViewModel> GetLocationPdtTreeAsyncByEnterprise(
            GetLocationPdtTreeByEnterpriseCommand request);
    }
}
