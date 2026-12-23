using Petronas.Domain.Commands.MasterData.MDEmailSending;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    public class MDEmailSendingController : BaseController
    {
        private readonly IMDEmailSendingService _mdEmailSendingService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDEmailSendingController(IMDEmailSendingService mdEmailSendingService)
        {
            _mdEmailSendingService = mdEmailSendingService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/MdEmailSending/GetMDEmailSendingByEnterpriseID")]
        [SwaggerOperation("GetMDEmailSendingByEnterpriseID")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetMDEmailSendingByEnterprise(Guid? id)
        {
            var command = new GetMDEmailSendingByEnterpriseIdCommand
            {
                MDEnterpriseId = id
            };

            var mdEmailSending = await _mdEmailSendingService.GetMDEmailSendingByEnterpriseID(command);

            if (mdEmailSending == null)
            {
                return NotFound();
            }

            return Ok(mdEmailSending);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/MdEmailSending/CreateMDEmailSending")]
        [SwaggerOperation("CreateMDEmailSending")]
        [SwaggerResponse(200, type: typeof(MDEmailSendingViewModel))]
        public async Task<IHttpActionResult> CreateMDEmailSending(
            [FromBody] CreateMDEmailSendingCommand request)
        {
            if (request == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdEmailSending = await _mdEmailSendingService.CreateAsync(request);

            return Ok(mdEmailSending);
        }
    }
}
