using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Common;
using Petronas.WebApi.Helper;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    [RoutePrefix("v1/publicForm")]
    public class PublicFormController : BaseController
    {
        private readonly IPublicFormService _service;
        private readonly RedisHelper _redis = new RedisHelper("UAUC_Captcha_");

        public PublicFormController(IPublicFormService service)
        {
            _service = service;
        }
        
        [AllowAnonymous]
        [HttpPost]
        [Route("submitPublicForm")]
        [SwaggerOperation("submitPublicForm")]
        public async Task<IHttpActionResult> SubmitPublicForm(UAUCReportPublicFormCommand command)
        {
            if (!command.CaptchaId.HasValue || string.IsNullOrEmpty(command.CaptchaValue))
                return BadRequest("CAPTCHA null.");

            var captchaCode = _redis.GetData(command.CaptchaId.ToString().ToLower());
            if (string.IsNullOrEmpty(captchaCode))
            {
                return BadRequest("CAPTCHA cannot found or used.");
            }

            if (captchaCode.Trim().ToLower() != command.CaptchaValue.ToLower())
            {
                return BadRequest("CAPTCHA invalid.");
            }

            var qrCodeCommand = new GetQrCodeForPublicFormCommand
            {
                Id = command.QrCodeId
            };
            var qrCodeResult = await _service.GetQrCodeForPublicForm(qrCodeCommand);

            if(qrCodeResult == null)
            {
                return Ok(new { isSucess = false, ErrorMessage = "QR Code cannot null."});
            }

            var isActiveQr = qrCodeResult.IsActive.HasValue && qrCodeResult.IsActive.Value;
            if(!isActiveQr)
            {
                return Ok(new { isSucess = false, ErrorMessage = "QR Code is inactive.", isActiveQr = false });
            }

            var uaucReport = await _service.SubmitPublicForm(command);

            _redis.DeleteData(command.CaptchaId.ToString().ToLower());

            return Ok(new { isSucess = true, uaucReport, isActiveQr = true });
        }

        #region QR Code Form

        [HttpPost]
        [Route("getAllQrCodes")]
        [SwaggerOperation("getAllQrCodes")]
        [SwaggerResponse(200, type: typeof(QrCodeViewModel))]
        public async Task<IHttpActionResult> GetAllQrCodes([FromBody] GetAllQrCodesCommand command)
        {
            var result = await _service.GetAllQrCodes(command);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("getQrCodeForPublicForm")]
        [SwaggerOperation("getQrCodeForPublicForm")]
        [SwaggerResponse(200, type: typeof(QrCodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the getQrCodeForPublicForm was not found")]
        public async Task<IHttpActionResult> GetQrCodeForPublicForm(Guid id)
        {
            var cmd = new GetQrCodeForPublicFormCommand
            {
                Id = id
            };

            var result = await _service.GetQrCodeForPublicForm(cmd);
            return Ok(result);
        }

        [HttpGet]
        [Route("getQrCodeById")]
        [SwaggerOperation("getQrCodeById")]
        [SwaggerResponse(200, type: typeof(QrCodeViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the getQrCodeById was not found")]
        public async Task<IHttpActionResult> GetQrCodeById(Guid id)
        {
            var cmd = new GetQrCodeCommand
            {
                Id = id
            };

            var result = await _service.GetQrCodeById(cmd);
            return Ok(result);
        }

        [HttpPost]
        [Route("createUpdateQrCode")]
        [SwaggerOperation("createUpdateQrCode")]
        public async Task<IHttpActionResult> CreateUpdateQrCode(CreateUpdateQrCodeCommand command)
        {
            var result = await _service.CreateUpdateQrCode(command);
            return Ok(result);
        }

        [HttpGet]
        [Route("checkDuplicateQrCodeLocation")]
        [SwaggerOperation("checkDuplicateQrCodeLocation")]
        [SwaggerResponse(200, type: typeof(bool))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the checkDuplicateQrCodeLocation was not found")]
        public async Task<IHttpActionResult> CheckDuplicateQrCodeLocation(Guid id, Guid opuId, Guid locationId)
        {
            var cmd = new CheckDuplicateQrCodeLocationCommand
            {
                Id = id,
                OpuId = opuId,
                LocationId = locationId
            };

            var result = await _service.CheckDuplicateQrCodeLocation(cmd);
            return Ok(result);
        }

        [HttpGet]
        [Route("getQrActionBys")]
        [SwaggerOperation("getQrActionBys")]
        [SwaggerResponse(200, type: typeof(List<KeyValueViewModel>))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the getQrActionBys was not found")]
        public async Task<IHttpActionResult> GetQrActionBys(Guid opuId)
        {
            var cmd = new GetQrActionBysCommand
            {
                OpuId = opuId
            };

            var result = await _service.GetQrActionBys(cmd);
            return Ok(result);
        }

        #endregion
    }
}
