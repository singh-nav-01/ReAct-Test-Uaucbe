using Petronas.Core.Common;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;
using WebApi.OutputCache.V2;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/dropDownList")]
    public class DropDownListController : BaseController
    {
        private readonly IDropDownListService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public DropDownListController(IDropDownListService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getUserRoleLocationMapping")]
        [SwaggerOperation("getUserRoleLocationMapping")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetUserRoleLocationMapping()
        {
            var result = await _service.GetUserRoleLocationMappingAsync(new GetUserRoleLocationMappingCommand());

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllSponsoringDepartment")]
        [SwaggerOperation("getAllSponsoringDepartment")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllSponsoringDepartment(Guid? uaucReportId = null, Guid? enterpriseId = null)
        {
            var cmd = new GetAllSponsoringDepartmentCommand
            {
                UAUCReportId = uaucReportId,
                EnterpriseId = enterpriseId
            };

            var sponsoringDepartment = await _service.GetAllSponsoringDepartmentAsync(cmd);

            if (sponsoringDepartment == null)
            {
                return NotFound();
            }

            return Ok(sponsoringDepartment);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getDepartment")]
        [SwaggerOperation("getDepartment")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If department was not found")]
        public async Task<IHttpActionResult> GetDepartment()
        {
            var cmd = new GetDepartmentCommand();

            var department = await _service.GetDepartmentAsync(cmd);

            if (department == null)
            {
                return NotFound();
            }

            return Ok(department);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("get-sub-department")]
        [SwaggerOperation("get-sub-department")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If sub department was not found")]
        public async Task<IHttpActionResult> GetSubDepartment(Guid? enterpriseId = null)
        {
            var cmd = new GetAllSubDepartmentCommand
            {
                EnterpriseId = enterpriseId
            };

            var department = await _service.GetSubDepartmentAsync(cmd);

            if (department == null)
            {
                return NotFound();
            }

            return Ok(department);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllOrganization/{id}")]
        [SwaggerOperation("getAllOrganization")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the organization was not found")]
        public async Task<IHttpActionResult> getAllOrganization(Guid? id)
        {
            var cmd = new GetAllOrganizationCommand();
            cmd.UAUCReportId = id;

            cmd.UAUCReportId = id;
            var organization = await _service.GetAllOrganizationAsync(cmd);

            if (organization == null)
            {
                return NotFound();
            }

            return Ok(organization);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllEndorserByLocation/{id}")]
        [SwaggerOperation("getAllEndorserByLocation")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllEndorserByLocation(Guid id)
        {
            var cmd = new GetEndorserByLocationCommand
            {
                MdLocationId = id
            };

            var endorser = await _service.GetEndorserByLocaytionAsync(cmd);

            if (endorser == null)
            {
                return NotFound();
            }

            return Ok(endorser);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllResumptionAuthorityByLocation/{id}")]
        [SwaggerOperation("getAllResumptionAuthorityByLocation")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllResumptionAuthorityByLocation(Guid id)
        {
            var cmd = new GetResumptionAuthorityByLocationCommand
            {
                MdLocationId = id
            };

            var endorser = await _service.GetResumptionAuthorityByLocationAsync(cmd);

            if (endorser == null)
            {
                return NotFound();
            }

            return Ok(endorser);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllActionType")]
        [SwaggerOperation("getAllActionType")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllActionType()
        {
            var cmd = new GetAllActionTypeCommand();

            var actionTypes = await _service.GetAllActionTypeAsync(cmd);

            if (actionTypes == null)
            {
                return NotFound();
            }

            return Ok(actionTypes);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllActionCompletionStatus")]
        [SwaggerOperation("getAllActionCompletionStatus")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllActionCompletionStatus()
        {
            var cmd = new GetAllActionCompletionStatusCommand();

            var actionCompletions = await _service.GetAllActionCompletionStatusAsync(cmd);

            if (actionCompletions == null)
            {
                return NotFound();
            }

            return Ok(actionCompletions);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("getAllCheckListByType")]
        [SwaggerOperation("getAllCheckListByType")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no CheckList was not found")]
        public async Task<IHttpActionResult> GetAllCheckListByType([FromBody] GetAllCheckListByTypeCommand cmd)
        {
            var result = await _service.GetAllCheckListByTypeAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }


            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("getSelectedInactivedCheckListByType")]
        [SwaggerOperation("getAllCheckListByType")]
        [SwaggerResponse(200, type: typeof(CheckListViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no CheckList was not found")]
        public async Task<IHttpActionResult> GetSelectedInactivedCheckListByType([FromBody] GetSelectedInactivedCheckListByTypeCommand cmd)
        {
            var result = await _service.GetSelectedInactivedCheckListByTypeAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }


            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllPriority")]
        [SwaggerOperation("getAllPriority")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllPriority()
        {
            var cmd = new GetAllPriorityCommand();

            var result = await _service.GetAllPriorityAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("getAllSWACategory")]
        [SwaggerOperation("getAllSWACategory")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllSWACategory([FromBody] GetAllSwaCategoryCommand cmd)
        {
            var category = await _service.GetAllSWACategoryAsync(cmd);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllActivity/{id}")]
        [SwaggerOperation("getAllActivity")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the activity was not found")]
        public async Task<IHttpActionResult> getAllActivity(Guid? id)
        {

            var cmd = new GetAllActivityCommand();
            cmd.UAUCReportId = id;

            var category = await _service.GetAllActivityAsync(cmd);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("getAllLevel")]
        [SwaggerOperation("getAllLevel")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        [CacheOutput(ClientTimeSpan = 86400, ServerTimeSpan = 86400)]
        public async Task<IHttpActionResult> GetAllLevel(GetAllLevelCommand request)
        {
            var levels = await _service.GetAllLevelAsync(request);

            if (levels == null)
            {
                return NotFound();
            }

            return Ok(levels);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getVendorByEnterprise/{id}")]
        [SwaggerOperation("getVendorByEnterprise")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetVendorByEnterprise(Guid id)
        {
            var cmd = new GetVendorByEnterpriseCommand
            {
                MdEnterpriseId = id
            };

            var result = await _service.GetVendorByEnterpriseAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllIncidentType")]
        [SwaggerOperation("getAllIncidentType")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the IncidentType was not found")]
        public async Task<IHttpActionResult> GetAllIncidentType()
        {
            var cmd = new GetAllIncidentTypeCommand();

            var incidentTypes = await _service.GetAllIncidentTypeAsync(cmd);

            if (incidentTypes == null)
            {
                return NotFound();
            }

            return Ok(incidentTypes);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("action-item-status")]
        [SwaggerOperation("Action Item Status")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Action Item Status was not found")]
        public IHttpActionResult GetActionItemStatuses()
        {
            var lstData = typeof(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus).GetFields(BindingFlags.Public |
                    BindingFlags.Static |
                    BindingFlags.FlattenHierarchy)
                .Where(fi => fi.IsLiteral && !fi.IsInitOnly).Select(t => new KeyValueViewModel()
                { Id = t.GetRawConstantValue().ToString(), Name = t.GetRawConstantValue().ToString() })
                .Where(t => t.Name != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Initial)
                .OrderBy(t => t.Name);

            return Ok(lstData);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllTypeOfEmergencyResponse")]
        [SwaggerOperation("getAllTypeOfEmergencyResponse")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllTypeOfEmergencyResponse()
        {
            var cmd = new GetAllTypeOfEmergencyResponseCommand();

            var results = await _service.GetAllTypeOfEmergencyResponseAsync(cmd);

            if (results == null)
            {
                return NotFound();
            }

            return Ok(results);
        }

        [HttpGet]
        [Route("getAllMdFiveStarRating")]
        [SwaggerOperation("GetAllMdFiveStarRating")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllMdFiveStarRating()
        {
            var cmd = new GetAllMdFiveStarRatingCommand();

            var results = await _service.GetAllMdFiveStarRatingAsync(cmd);

            if (results == null)
            {
                return NotFound();
            }

            return Ok(results);
        }

        [HttpGet]
        [Route("getAllMdFiveStarTenant")]
        [SwaggerOperation("GetAllMdFiveStarTenant")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Role was not found")]
        public async Task<IHttpActionResult> GetAllMdFiveStarTenant()
        {
            var cmd = new GetAllMdFiveStarTenantCommand();

            var results = await _service.GetAllMdFiveStarTenantAsync(cmd);

            if (results == null)
            {
                return NotFound();
            }

            return Ok(results);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("GetAllCompany")]
        [SwaggerOperation("GetAllCompany")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If GetAllCompany was not found")]
        public async Task<IHttpActionResult> GetAllCompany([FromUri] GetAllCompanyCommand request)
        {
            if (request == null)
                request = new GetAllCompanyCommand();

            var result = await _service.GetAllCompanyAsync(request);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAllOrgUnit")]
        [SwaggerOperation("GetAllOrgUnit")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If OrgUnit was not found")]
        public async Task<IHttpActionResult> GetAllOrgUnit([FromUri] GetAllOrgUnitCommand request)
        {
            if (request == null)
                request = new GetAllOrgUnitCommand();

            var result = await _service.GetAllOrgUnitAsync(request);
            return Ok(result);
        }

        [HttpGet]
        [Route("opu")]
        [SwaggerOperation("Get All MdEnterprise")]
        public async Task<IHttpActionResult> GetAllMdEnterprise([FromUri] GetAllOrgUnitCommand request)
        {
            if (request == null)
                request = new GetAllOrgUnitCommand();

            var result = await _service.GetAllOrgUnitAsync(request);
            return Ok(result);
        }

        [HttpPost]
        [Route("getUsersByRoleAndEnterprise")]
        [SwaggerOperation("getUsersByRoleAndEnterprise")]
        [SwaggerResponse(HttpStatusCode.NotFound, "getUsersByRoleAndEnterprise was not found")]
        public async Task<IHttpActionResult> GetUsersByRoleAndEnterprise(GetUsersByRoleAndEnterpriseCommand command)
        {
            var result = await _service.GetUsersByRoleAndEnterprise(command);
            return Ok(result);
        }
    }
}