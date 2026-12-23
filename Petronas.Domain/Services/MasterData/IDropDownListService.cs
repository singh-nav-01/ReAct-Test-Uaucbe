using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IDropDownListService
    {
        Task<IEnumerable<KeyValueViewModel>> GetUserRoleLocationMappingAsync(GetUserRoleLocationMappingCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetEndorserByLocaytionAsync(GetEndorserByLocationCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetResumptionAuthorityByLocationAsync(GetResumptionAuthorityByLocationCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllOrganizationAsync(GetAllOrganizationCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetVendorByEnterpriseAsync(GetVendorByEnterpriseCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllSponsoringDepartmentAsync(GetAllSponsoringDepartmentCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetDepartmentAsync(GetDepartmentCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllActionTypeAsync(GetAllActionTypeCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllActionCompletionStatusAsync(GetAllActionCompletionStatusCommand request);

        Task<IEnumerable<KeyValueCheckListViewModel>> GetAllCheckListByTypeAsync(GetAllCheckListByTypeCommand request);

        Task<Dictionary<string, string>> GetSelectedInactivedCheckListByTypeAsync(GetSelectedInactivedCheckListByTypeCommand request);

        Task<IEnumerable<PriorityViewModel>> GetAllPriorityAsync(GetAllPriorityCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllSWACategoryAsync(GetAllSwaCategoryCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllActivityAsync(GetAllActivityCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllLevelAsync(GetAllLevelCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllIncidentTypeAsync(GetAllIncidentTypeCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetSubDepartmentAsync(GetAllSubDepartmentCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetAllTypeOfEmergencyResponseAsync(GetAllTypeOfEmergencyResponseCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetAllMdFiveStarRatingAsync(GetAllMdFiveStarRatingCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetAllMdFiveStarTenantAsync(GetAllMdFiveStarTenantCommand request);

        Task<IEnumerable<KeyValueViewModel>> GetAllCompanyAsync(GetAllCompanyCommand request);
        Task<IEnumerable<KeyValueViewModel>> GetAllOrgUnitAsync(GetAllOrgUnitCommand request);

        Task<List<KeyValueViewModel>> GetUsersByRoleAndEnterprise(GetUsersByRoleAndEnterpriseCommand request);
    }
}