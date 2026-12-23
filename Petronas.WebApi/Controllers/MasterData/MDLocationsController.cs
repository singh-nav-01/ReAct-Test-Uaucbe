using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Swashbuckle.Swagger;
using Petronas.Data.Managers;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mdLocations")]
    public class MdLocationsController : BaseController
    {
        private readonly IMDLocationService _mdLocationService;
        private readonly IApplicationSignInManager _signInManager;
        ///<Summary>
        /// 
        ///</Summary>
        public MdLocationsController(IMDLocationService service, IApplicationSignInManager signInManager)
        {
            _mdLocationService = service;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Create mdLocation
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new mdLocation.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("CreateUpdateMDLocations")]
        [SwaggerOperation("CreateUpdateMDLocations")]
        [SwaggerResponse(200, type: typeof(MdLocationViewModel))]
        public async Task<IHttpActionResult> CreateUpdateLocations([FromBody] CreateUpdateMDLocationCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdLocationService.CreateUpdateAsync(body);

            return Ok(mdLocation);
        }

        /// <summary>
        /// Get a mdLocation
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the mdLocation that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMdLocation")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetMdLocation(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var mdLocation = await _mdLocationService.GetAsync(cmd);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        /// <summary>
        /// Search mdLocations
        /// </summary>
        /// <remarks></remarks>
        /// <param name="keyword">The mdLocations name to search, to search all leave this empty</param>
        /// <param name="includeInactive">Only admin can view inactive items</param>
        /// <param name="pageNumber">Page number of the mdLocation record. Default is 1.</param>
        /// <param name="pageSize">Number of rows to return per page. Default is 20.</param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [Route]
        [SwaggerOperation("SearchMDLocations")]
        [SwaggerResponse(200, type: typeof(MdLocationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchMDLocations(
            [FromUri] string keyword = "",
            [FromUri] bool includeInactive = false,
            [FromUri] bool? isActive = null,
            [FromUri] int pageNumber = 0,
            [FromUri] int pageSize = 10)
        {
            var cmd = new SearchCommand
            {
                Keyword = keyword,
                IncludeInactive = includeInactive,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive
            };

            var mdLocations = await _mdLocationService.SearchAsync(cmd);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Search filter mdLocations
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDLocations")]
        [SwaggerResponse(200, type: typeof(MdLocationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchFilterMdLocations([FromBody] SearchCommand filter)
        {
            var mdLocations = await _mdLocationService.SearchAsync(filter);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Search filter mdLocations
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpPut]
        [Route("changeOrder")]
        [SwaggerOperation("ChangeLocationOrder")]
        [SwaggerResponse(200, type: typeof(MdLocationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> ChangeLocationOrder([FromBody] ChangeOrderMdLocationCommand model)
        {
            var mdLocations = await _mdLocationService.ChangeOrder(model);

            return Ok(mdLocations);
        }

        /// <summary>
        /// Search mdLocations
        /// </summary>
        /// <remarks></remarks>       
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpPost]
        [Route("vmdLocationsByType")]
        [SwaggerOperation("SearchMdLocationsByType")]
        [SwaggerResponse(200, type: typeof(MdLocationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchMdLocationsByType([FromBody] SearchMDLocationByTypeCommand cmd)
        {
            var mdLocations = await _mdLocationService.SearchAsyncByType(cmd);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Get Department by EnterpriseId mdLocations
        /// </summary>
        /// <remarks></remarks>        
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [Route("GetLocationTreeAsyncByEnterprise")]
        [SwaggerOperation("GetLocationTreeAsyncByEnterprise")]
        [SwaggerResponse(200, type: typeof(TreeNodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetLocationTreeAsyncByEnterprise(
            [FromUri] Guid? id = null,
            [FromUri] string type = "",
            [FromUri] bool includeInactive = false,
            [FromUri] bool IncludeLocationHome = false)
        {
            var cmd = new GetLocationTreeByEnterpriseCommand
            {
                EnterpriseId = id,
                IncludeInactive = includeInactive,
                Type = type,
                IncludeLocationHome = true
            };

            var mdLocations = await _mdLocationService.GetLocationTreeAsyncByEnterprise(cmd);

            if (mdLocations == null)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "LOCATION_NOT_FOUND"));
            }

            return Ok(mdLocations);
        }

        [HttpGet]
        [Route("GetImLocationTreeAsyncByEnterprise")]
        [SwaggerOperation("GetImLocationTreeAsyncByEnterprise")]
        [SwaggerResponse(200, type: typeof(TreeNodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetImLocationTreeAsyncByEnterprise(
            [FromUri] Guid? id = null)
        {
            try
            {
                var imUrl = CommonHelper.GetAppSetting(Constant.Configuration.IMRootApiUrl);
                var accessKey = CommonHelper.GetAppSetting(Constant.Configuration.ImAccessKey);
                accessKey = !string.IsNullOrEmpty(accessKey) ? accessKey : "__REPLACE_ME__";
                imUrl = !string.IsNullOrEmpty(imUrl) ? imUrl : "https://hsseim.petronas.com/webapi/";
                id = id.HasValue ? id.Value : _signInManager.ListSelectedOpuIds.FirstOrDefault();

                var response =
                    ApiHelper.Get(
                        $"{imUrl}/api/v1/uauc-service/get-location?opuId={id}&accessKey={accessKey}");

                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsAsync<LocationMinimumTreeNodeViewModel>();
                    ReformatData(data);
                    return Ok(data);
                }
            }
            catch
            {
                return Ok(new LocationMinimumTreeNodeViewModel()
                {
                    IsSelectedUAUCForm = true, Name = "Root",
                });
            }
            return InternalServerError();
        }

        private void ReformatData(LocationMinimumTreeNodeViewModel model)
        {
            if (model != null)
            {
                if (model.Children != null && model.Children.Any())
                {
                    foreach (var child in model.Children)
                    {
                        ReformatData(child);
                    }
                }
                else
                {
                    model.IsSelectedUAUCForm = true;
                }

            }
        }

        /// <summary>
        /// Get Department by EnterpriseId mdLocations
        /// </summary>
        /// <remarks></remarks>        
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [Route("GetLocationTreeWithEndorserByEnterprise")]
        [SwaggerOperation("GetLocationTreeWithEndorserByEnterprise")]
        [SwaggerResponse(200, type: typeof(LocationMinimumTreeNodeWithEndorserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetLocationTreeWithEndorserByEnterprise(
            [FromUri] Guid? id = null,
            [FromUri] string type = "",
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetLocationTreeByEnterpriseCommand
            {
                EnterpriseId = id,
                IncludeInactive = includeInactive,
                Type = type
            };

            var mdLocations = await _mdLocationService.GetLocationTreeWithEndorserByEnterprise(cmd);

            if (mdLocations == null)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "LOCATION_NOT_FOUND"));
            }

            return Ok(mdLocations);
        }


        /// <summary>
        /// Get Department by EnterpriseId mdLocations
        /// </summary>
        /// <remarks></remarks>        
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [AllowAnonymous]
        [Route("GetLocationTreeAsyncByEnterpriseForUAUC")]
        [SwaggerOperation("GetLocationTreeAsyncByEnterpriseForUAUC")]
        [SwaggerResponse(200, type: typeof(TreeNodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetLocationTreeAsyncByEnterpriseForUAUC(
            [FromUri] Guid? id = null,
            [FromUri] string type = "",
            [FromUri] bool includeInactive = false,
            [FromUri] bool IncludeLocationHome = false)
        {
            var cmd = new GetLocationTreeByEnterpriseCommand
            {
                EnterpriseId = id,
                IncludeInactive = includeInactive,
                Type = type,
                IsFilterForUauc = true,
                IncludeLocationHome = IncludeLocationHome
            };

            var mdLocations = await _mdLocationService.GetLocationTreeAsyncByEnterprise(cmd);

            if (mdLocations == null)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "LOCATION_NOT_FOUND"));
            }

            return Ok(mdLocations);
        }


        /// <summary>
        /// Get Department by EnterpriseId mdLocations and RecordId
        /// </summary>
        /// <remarks></remarks>        
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [Route("GetLocationTreeAsyncByEnterpriseAndRecordId")]
        [SwaggerOperation("GetLocationTreeAsyncByEnterpriseAndRecordId")]
        [SwaggerResponse(200, type: typeof(TreeNodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetLocationTreeAsyncByEnterpriseAndRecordId(
            [FromUri] Guid? id = null,
            [FromUri] Guid? recordid = null,
            [FromUri] string type = "",
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetLocationTreeByEnterpriseCommand
            {
                EnterpriseId = id,
                UaucReportId = recordid,
                Type = type,
                IsFilterForUauc = true
            };

            var mdLocations = await _mdLocationService.GetLocationTreeAsyncByEnterprise(cmd);

            if (mdLocations == null)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "LOCATION_NOT_FOUND"));
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Get Department by EnterpriseId mdLocations and RecordId
        /// </summary>
        /// <remarks></remarks>        
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdLocation found</response>
        [HttpGet]
        [Route("GetLocationPdtTreeByEnterpriseAsync")]
        [SwaggerOperation("GetLocationPdtTreeByEnterpriseAsync")]
        [SwaggerResponse(200, type: typeof(TreeNodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        //[CompressFilter]
        public async Task<IHttpActionResult> GetLocationPdtTreeByEnterpriseAsync(
            [FromUri] Guid? id = null,
            [FromUri] Guid? recordid = null,
            [FromUri] string type = "",
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetLocationPdtTreeByEnterpriseCommand
            {
                EnterpriseId = id,
                UaucReportId = recordid,
                Type = type,
                IsFilterForUauc = true
            };

            var mdLocations = await _mdLocationService.GetLocationPdtTreeAsyncByEnterprise(cmd);

            if (mdLocations == null)
            {
                return new ResponseMessageResult(Request.CreateErrorResponse(HttpStatusCode.NotFound, "LOCATION_NOT_FOUND"));
            }

            return Ok(mdLocations);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("LocationDateTimeJob")]
        [SwaggerOperation("LocationDateTimeJob")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> LocationDateTimeJob()
        {
            var command = new LocationDateTimeJobCommand();
            var mdLocations = await _mdLocationService.LocationDateTimeJobAsync(command);

            return Ok(mdLocations);
        }
    }
}