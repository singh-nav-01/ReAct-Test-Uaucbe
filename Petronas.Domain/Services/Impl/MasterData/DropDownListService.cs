using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class DropDownListService : BaseService, IDropDownListService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        private readonly IApplicationSignInManager _signInManager;

        public DropDownListService(ICommandProcessor commandProcessor, IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(commandProcessor)
        {
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
        }

        public Task<IEnumerable<KeyValueViewModel>> GetUserRoleLocationMappingAsync(GetUserRoleLocationMappingCommand request)
        {
            return commandProcessor.ProcessAsync<GetUserRoleLocationMappingCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetEndorserByLocaytionAsync(GetEndorserByLocationCommand request)
        {
            return commandProcessor.ProcessAsync<GetEndorserByLocationCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetResumptionAuthorityByLocationAsync(GetResumptionAuthorityByLocationCommand request)
        {
            return commandProcessor.ProcessAsync<GetResumptionAuthorityByLocationCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllOrganizationAsync(GetAllOrganizationCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllOrganizationCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllSponsoringDepartmentAsync(GetAllSponsoringDepartmentCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllSponsoringDepartmentCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetDepartmentAsync(GetDepartmentCommand request)
        {
            return commandProcessor.ProcessAsync<GetDepartmentCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public async Task<IEnumerable<KeyValueViewModel>> GetSubDepartmentAsync(GetAllSubDepartmentCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request != null && request.EnterpriseId.HasValue && request.EnterpriseId != Guid.Empty)
                opuId = request.EnterpriseId.Value;

            var data = await _unitOfWork.MDLocationRepository
                .GetQuery(t => t.MDEnterpriseId == opuId && t.LocationType.Name == Constant.LocationType.SubDepartment)
                .OrderBy(t => t.Name)
                .Select(t =>
                    new KeyValueViewModel()
                    {
                        IdGuid = t.Id,
                        Name = t.Name
                    }).ToListAsync();
            return data;
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllActionTypeAsync(GetAllActionTypeCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllActionTypeCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllActionCompletionStatusAsync(GetAllActionCompletionStatusCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllActionCompletionStatusCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueCheckListViewModel>> GetAllCheckListByTypeAsync(GetAllCheckListByTypeCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllCheckListByTypeCommand, IEnumerable<KeyValueCheckListViewModel>>(request);
        }

        public Task<Dictionary<string, string>> GetSelectedInactivedCheckListByTypeAsync(GetSelectedInactivedCheckListByTypeCommand request)
        {
            return commandProcessor.ProcessAsync<GetSelectedInactivedCheckListByTypeCommand, Dictionary<string, string>>(request);
        }

        public Task<IEnumerable<PriorityViewModel>> GetAllPriorityAsync(GetAllPriorityCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllPriorityCommand, IEnumerable<PriorityViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllSWACategoryAsync(GetAllSwaCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllSwaCategoryCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllActivityAsync(GetAllActivityCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllActivityCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllLevelAsync(GetAllLevelCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllLevelCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetVendorByEnterpriseAsync(GetVendorByEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetVendorByEnterpriseCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllIncidentTypeAsync(GetAllIncidentTypeCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllIncidentTypeCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllTypeOfEmergencyResponseAsync(GetAllTypeOfEmergencyResponseCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllTypeOfEmergencyResponseCommand, IEnumerable<KeyValueViewModel>>(request);
        }
        public Task<IEnumerable<KeyValueViewModel>> GetAllMdFiveStarRatingAsync(GetAllMdFiveStarRatingCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllMdFiveStarRatingCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllMdFiveStarTenantAsync(GetAllMdFiveStarTenantCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllMdFiveStarTenantCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllCompanyAsync(GetAllCompanyCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllCompanyCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<IEnumerable<KeyValueViewModel>> GetAllOrgUnitAsync(GetAllOrgUnitCommand request)
        {
            return commandProcessor.ProcessAsync<GetAllOrgUnitCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<List<KeyValueViewModel>> GetUsersByRoleAndEnterprise(GetUsersByRoleAndEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetUsersByRoleAndEnterpriseCommand, List<KeyValueViewModel>>(request);
        }
    }
}