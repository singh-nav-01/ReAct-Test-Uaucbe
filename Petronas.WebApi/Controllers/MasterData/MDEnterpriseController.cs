using Microsoft.Azure.EventGrid;
using Microsoft.Azure.EventGrid.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/mdEnterprise")]
    public class MdEnterpriseController : BaseController
    {
        private readonly IMDEnterpriseService _mdEnterpriseService;
        ///<Summary>
        /// 
        ///</Summary>
        public MdEnterpriseController(IMDEnterpriseService service)
        {
            _mdEnterpriseService = service;
        }

        /// <summary>
        /// Create MDEnterprise
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route]
        [SwaggerOperation("CreateMDEnterprise")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        public async Task<IHttpActionResult> CreateMDEnterprise([FromBody] CreateMDEnterpriseCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            // TODO: Implement later
            var result = await _mdEnterpriseService.CreateAsync(cmd);

            return Ok(result);
        }

        /// <summary>
        /// Search MDEnterprise
        /// </summary>
        /// <remarks></remarks>
        /// <param name="filter"></param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No MDEnterprise found</response>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchEnterprise")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no MDEnterprise was not found")]
        public async Task<IHttpActionResult> SearchEnterprise([FromBody] SearchCommand filter)
        {
            var result = await _mdEnterpriseService.SearchAsync(filter);
            // TODO: Implement later
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        /// <summary>
        /// Get a MDEnterprise
        /// </summary>
        /// <param name="id">The id of the MDEnterprise that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive Items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMDEnterprise")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the MDEnterprise was not found")]
        public async Task<IHttpActionResult> GetMDEnterprise(
            Guid id,
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _mdEnterpriseService.GetAsync(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get Enterprise tree by EnterpriseId
        /// </summary>
        /// <remarks></remarks>       
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdEnterprise found</response>
        [HttpGet]
        [AllowAnonymous]
        [Route("GetEnterpriseTreeByEnterpriseId")]
        [SwaggerOperation("GetEnterpriseTreeByEnterpriseId")]
        [SwaggerResponse(200, type: typeof(KeyValueViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> GetEnterpriseTreeByEnterpriseId(
            [FromUri] Guid? enterpriseId = null, [FromUri] bool? onlyGetActive = null, [FromUri] bool? onlyGetCurrentOpu = null
        )
        {
            var cmd = new GetMdEnterpriseTreeByEnterpriseCommand
            {
                EnterpriseId = enterpriseId,
                ShouldGetActiveOnly = onlyGetActive.HasValue && onlyGetActive.Value,
                ShouldGetCurrentOpuOnly = onlyGetCurrentOpu.HasValue && onlyGetCurrentOpu.Value
            };

            var mdLocations = await _mdEnterpriseService.GetEnterpriseTreeByEnterpriseId(cmd);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Get Enterprise tree for current user
        /// </summary>
        /// <remarks></remarks>       
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdEnterprise found</response>
        [HttpGet]
        [Route("GetEnterpriseTreeForCurrentUser")]
        [SwaggerOperation("GetEnterpriseTreeForCurrentUser")]
        [SwaggerResponse(200, type: typeof(KeyValueViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdEnterprise was not found")]
        public async Task<IHttpActionResult> GetEnterpriseTreeForCurrentUser()
        {
            var cmd = new GetMdEnterpriseTreeForCurrentUserCommand();

            var mdLocations = await _mdEnterpriseService.GetEnterpriseTreeForCurrentUser(cmd);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        /// <summary>
        /// Get List Enterprise by Name
        /// </summary>
        /// <remarks></remarks>       
        /// <response code="200">successful operation</response>
        /// <response code="404">No mdEnterprise found</response>
        [HttpGet]
        [Route("GetListIdEnterpriseByName")]
        [SwaggerOperation("GetListIdEnterpriseByName")]
        [SwaggerResponse(200, type: typeof(MDListEnterpriseIdViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdEnterprise was not found")]
        public async Task<IHttpActionResult> GetListEnterpriseByName(string OpuNameParent)
        {
            var cmd = new GetListEnterpriseByNameCommand();
            cmd.OpuNameParent = OpuNameParent;

            var mdLocations = await _mdEnterpriseService.GetListEnterpriseByName(cmd);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }


        /// <summary>
        /// Update a MDEnterprise
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">userRole not found</response>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateMDEnterprise")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> UpdateMDEnterprise([FromBody] UpdateMDEnterpriseCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _mdEnterpriseService.UpdateAsync(cmd);

            if (!result)
                return NotFound();

            return Ok(true);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("syncEnterprise")]
        [SwaggerOperation("syncEnterprise")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no Item was not found")]
        public async Task<IHttpActionResult> SyncEnterprise()
        {
            try
            {
                HttpClient client = new HttpClient();
                var url = CommonHelper.GetAppSetting(Constant.Configuration.IM_URL);
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.GetAsync("api/EnterpriseService/GetAllEnterprise");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var lstObj = JsonConvert.DeserializeObject<List<MdEnterpriseSyncCommand>>(result);
                    var data = await _mdEnterpriseService.SyncEnterprise(lstObj);
                    return Ok();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }

        ///<Summary>
        /// Azure Event Grid Enterprise Subscription
        ///</Summary>      
        [HttpPost]
        [Route("event-grid-enterprise-subscription")]
        [SwaggerOperation("EventGridEnterpriseSubscription")]
        public async Task<IHttpActionResult> EventGridEnterpriseSubscription(string accessKey, [FromBody] EventGridEvent[] events)
        {

            //validate event subscription
            if (events == null) return BadRequest();

            var json = new JavaScriptSerializer().Serialize(events);
            System.Diagnostics.Trace.TraceInformation($"events: {json}");

            //read event data
            foreach (EventGridEvent eventGridEvent in events)
            {
                if (eventGridEvent.EventType == EventTypes.EventGridSubscriptionValidationEvent)
                {
                    System.Diagnostics.Trace.TraceInformation("EventGridSubscriptionValidationEvent");

                    var data = (eventGridEvent.Data as JObject)?.ToObject<SubscriptionValidationEventData>();
                    var response = new SubscriptionValidationResponse(data?.ValidationCode);
                    return Ok(response);
                }

                var appSettingAccessKey = CommonHelper.GetAppSetting(Constant.Configuration.EventGridAccessKey);
                if (accessKey != appSettingAccessKey)
                {
                    System.Diagnostics.Trace.TraceError($"accessKey: {accessKey}");
                    var result = new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.Forbidden,
                        ReasonPhrase = "Access Key not invalid.",
                    };

                    return ResponseMessage(result);
                }

                if (eventGridEvent.Data != null)
                {
                    var command = new EventGridEnterpriseSubscriptionCommand
                    {
                        Data = eventGridEvent.Data.ToString(),
                        Subject = eventGridEvent.Subject,
                        SubjectEventType = eventGridEvent.EventType,
                        Log = json
                    };

                    var result = await _mdEnterpriseService.EnterpriseSubscriptionAsync(command);

                    return Ok(eventGridEvent.Data);
                }
            }

            return BadRequest();
        }

        ///<Summary>
        /// Enterprise Integration with myHSSE
        ///</Summary>
        [HttpPost]
        [Route("enterprise-integration")]
        [SwaggerOperation("EnterpriseIntegration")]
        public async Task<IHttpActionResult> EnterpriseIntegration(
            string accessKey
        )
        {
            var appSettingAccessKey = CommonHelper.GetAppSetting(Constant.Configuration.EnterpriseIntegrationAccessKey);
            if (accessKey != appSettingAccessKey)
            {
                System.Diagnostics.Trace.TraceError($"accessKey: {accessKey}");
                var result = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Forbidden,
                    ReasonPhrase = "Access Key not invalid.",
                };

                return ResponseMessage(result);
            }

            var command = new EnterpriseIntegrationCommand();

            var data = await _mdEnterpriseService.EnterpriseIntegrationAsync(command);

            return Ok(data);
        }


        [HttpGet]
        [Route("GetListEnterpriseChildrenByParentName")]
        [SwaggerOperation("GetListEnterpriseChildrenByParentName")]
        [SwaggerResponse(200, type: typeof(List<MDEnterpriseViewModel>))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> GetListEnterpriseChildrenByParentName(string opuNameParent)
        {
            var listEnterpriseChildren = new GetListEnterpriseChildrenByParentNameCommand
            {
                OpuNameParent = opuNameParent
            };

            var listMdEntepriseChildren = await _mdEnterpriseService.GetListEnterpriseChildrenByParentName(listEnterpriseChildren);

            if (listMdEntepriseChildren == null)
            {
                return NotFound();
            }

            return Ok(listMdEntepriseChildren);
        }

        [HttpGet]
        [Route("GetListEnterpriseChildrenByParentId")]
        [SwaggerOperation("GetListEnterpriseChildrenByParentId")]
        [SwaggerResponse(200, type: typeof(List<MDEnterpriseViewModel>))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> GetListEnterpriseChildrenByParentId()
        {
            var opuIdParent = Guid.Parse(ConfigurationManager.AppSettings["EnterprisePDT"]);
            var listEnterpriseChildren = new GetListEnterpriseChildrenByParentIdCommand
            {
                OpuIdParent = opuIdParent
            };

            var listMdEntepriseChildren = await _mdEnterpriseService.GetListEnterpriseChildrenByParentId(listEnterpriseChildren);

            if (listMdEntepriseChildren == null)
            {
                return NotFound();
            }

            return Ok(listMdEntepriseChildren);
        }

        [HttpPut]
        [Route("updateEnterpriseByTypeMenu")]
        [SwaggerOperation("UpdateMDEnterpriseAisc")]
        [SwaggerResponse(200, type: typeof(MDEnterpriseViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> UpdateEnterpriseByTypeMenu([FromBody] UpdateMDEnterpriseByTypeMenuCommand cmd)
        {
            if (cmd == null)
                return BadRequest("Unable to parse body, please ensure the format is correct.");

            var result = await _mdEnterpriseService.UpdateEnterpriseByTypeMenuAsync(cmd);

            if (!result)
                return NotFound();

            return Ok(true);
        }

        [HttpGet]
        [Route("GetListEnterpriseByTypeMenu")]
        [SwaggerOperation("GetListEnterpriseByTypeMenu")]
        [SwaggerResponse(200, type: typeof(List<KeyValueViewModel>))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user role was not found")]
        public async Task<IHttpActionResult> GetListEnterpriseByTypeMenu(string enterpriseByTypeMenu)
        {
            var cmd = new GetListEnterpriseByTypeMenuCommand()
            {
                EnterpriseByTypeMenu = enterpriseByTypeMenu,
            };

            var listMdEnteprise = await _mdEnterpriseService.GetListEnterpriseByTypeMenuAsync(cmd);

            if (listMdEnteprise == null)
            {
                return NotFound();
            }

            return Ok(listMdEnteprise);
        }
    }
}