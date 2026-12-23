using Petronas.Domain.Commands.Services;
using Petronas.Domain.Services.Services;
using Swashbuckle.Swagger.Annotations;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Services
{
    ///<Summary>
    /// 
    ///</Summary>
    public class EmailServiceController : BaseController
    {
        private readonly IEmailService _emailService;
        ///<Summary>
        /// 
        ///</Summary>
        public EmailServiceController(IEmailService emailService)
        {
            _emailService = emailService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/EmailService/EmailServiceForEndorser")]
        [SwaggerOperation("EmailServiceForEndorser")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> EmailServiceForEndorser()
        {
            var command = new EmailServiceForEndorserCommand();
            var emailService = await _emailService.EmailServiceForEndorserAsync(command);

            return Ok(emailService);
        }

        [HttpGet]
        [Route("v1/EmailService/EmailServiceNearRepeatAndDuplicate")]
        [SwaggerOperation("EmailServiceNearRepeatAndDuplicate")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> EmailServiceNearRepeatAndDuplicate()
        {
            var command = new EmailServiceNearRepeatToEndorserCommand();
            var emailService = await _emailService.EmailServiceNearRepeatAndDuplicateAsync(command);

            return Ok(emailService);
        }

        [HttpGet]
        [Route("v1/EmailService/EmailServiceNotificationPotentialZetoViolations")]
        [SwaggerOperation("EmailServiceNotificationPotentialZetoViolations")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> EmailServiceNotificationPotentialZetoViolations()
        {
            var command = new EmailNotificationForPetentialZetoCommand();
            var emailService = await _emailService.EmailServiceNotificationPotentialZetoViolations(command);

            return Ok(emailService);
        }
    }
}
