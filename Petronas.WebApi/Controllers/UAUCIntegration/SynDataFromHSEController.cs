using IP.Products.Model.UAUCIntegration;
using Petronas.Domain.Commands.UAUCIntegration;
using Petronas.Domain.Services.UAUCIntegration;
using Swashbuckle.Swagger.Annotations;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.UAUCIntegration
{
    ///<Summary>
    /// 
    ///</Summary>
    public class SynDataFromHseController : BaseController
    {
        private readonly IUaucIntegrationService _uaucIntegrationService;
        ///<Summary>
        /// 
        ///</Summary>
        public SynDataFromHseController(IUaucIntegrationService service)
        {
            _uaucIntegrationService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UAUCIntegration/SynDataFromHSE")]
        [SwaggerOperation("SynDataFromHSE")]
        public async Task<IHttpActionResult> SynDataFromHSE([FromBody] UAUCIntegrationModel model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _uaucIntegrationService.SynDataFromHSE(model);

            return Ok(isSuccess);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UAUCIntegration/SynAttachmentHse")]
        [SwaggerOperation("SyncAttachmentHse")]
        public async Task<IHttpActionResult> SyncAttachmentHse()
        {


            var isSuccess = await _uaucIntegrationService.SynAttachmentHse(new SyncAttachmentHseCommand());

            return Ok(isSuccess);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UAUCIntegration/UpdateAttachment")]
        [SwaggerOperation("UpdateAttachment")]
        public async Task<IHttpActionResult> UpdateAttachment([FromBody] AttachmentIntegrationModel model)
        {


            var isSuccess = await _uaucIntegrationService.AttachmentUpdate(model);

            return Ok(isSuccess);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/UAUCIntegration/EnterpriseGetUhseTenantList")]
        [SwaggerOperation("EnterpriseGetUhseTenantList")]
        public async Task<IHttpActionResult> EnterpriseGetUhseTenantList()
        {

            var result =
                await _uaucIntegrationService.EnterpriseGetUhseTenantList(new EnterpriseGetUhseTenantListCommand());


            return Ok(result);
        }

        [HttpPost]
        [Route("v1/UAUCIntegration/sync-data-to-uhse")]
        [SwaggerOperation("SyncDataToUhse")]
        public async Task<IHttpActionResult> SyncDataToUhse()
        {

            var result = await _uaucIntegrationService.SyncDataToUhse(new SyncDataToUhseCommand());
            return Ok(result);
        }
    }
}