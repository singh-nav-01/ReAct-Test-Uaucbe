using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.UserTemplate;
using Swashbuckle.Swagger.Annotations;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    /// <summary>
    /// Business about template upload history management.
    /// </summary>
    public class ImportTemplateController : BaseController
    {
        #region Properties

        private readonly IImportTemplateService _importTemplateService;

        #endregion

        #region Constructor

        /// <summary>
        /// Initialize controller with injectors.
        /// </summary>
        public ImportTemplateController(IImportTemplateService importTemplateService)
        {
            _importTemplateService = importTemplateService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Download template that is used for importing user into system.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/import-template/sample-download")]
        public async Task<HttpResponseMessage> DownloadTemplateAsync([FromUri] DownloadSampleImportTemplateCommand command)
        {
            var downloadUserImportTemplateResult = await _importTemplateService.DownloadImportTemplateAsync(command);
            var stream = new MemoryStream(downloadUserImportTemplateResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = downloadUserImportTemplateResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }

        /// <summary>
        /// Download template that is used for importing user into system.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/import-template/uploaded-download")]
        public async Task<HttpResponseMessage> DownloadTemplateUploadHistoryAsync([FromBody] DownloadUploadedImportTemplateCommand command)
        {
            var downloadUserImportTemplateResult = await _importTemplateService.DownloadUploadedImportTemplateAsync(command);
            var stream = new MemoryStream(downloadUserImportTemplateResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = downloadUserImportTemplateResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }


        /// <summary>
        /// Upload import user template file.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/import-template/upload")]
        public async Task<HttpResponseMessage> UploadImportTemplateAsync(UploadImportTemplateCommand command)
        {
            if (command == null)
            {
                command = new UploadImportTemplateCommand();
                Validate(command);
            }

            if (!ModelState.IsValid)
                return Request.CreateResponse(BadRequest(ModelState));

            var uploadUserImportTemplateResult = await _importTemplateService.UploadImportTemplateAsync(command);
            if (!uploadUserImportTemplateResult.IsSuccessful)
            {
                return Request.CreateErrorResponse(uploadUserImportTemplateResult.StatusCode,
                    uploadUserImportTemplateResult.ErrorMessage);
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        /// <summary>
        /// Search imported user template.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/import-template/search")]
        [SwaggerResponse(HttpStatusCode.OK, "List of imported templates and their result", typeof(PaginatedResult<UserTemplateImportViewModel>))]
        public async Task<HttpResponseMessage> SearchImportedTemplateHistoriesAsync([FromBody] SearchImportTemplateUploadHistoriesCommand command)
        {

            var loadImportedUserTemplatesResult = await _importTemplateService.SearchImportTemplatesAsync(command);
            return Request.CreateResponse(HttpStatusCode.OK, loadImportedUserTemplatesResult);
        }

        [HttpGet]
        [Route("v1/import-template/exportUser")]
        [SwaggerResponse(HttpStatusCode.OK, "List of user and their result")]
        public async Task<HttpResponseMessage> ExportUserByEnterprise(Guid enterpriseId)
        {
            var command = new ExportListUserByEnterpriseCommand();
            command.EnterpriseId = enterpriseId;

            var exportUserResult = await _importTemplateService.ExportUsersByEnterprise(command);

            var stream = new MemoryStream(exportUserResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = exportUserResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }

        [HttpPost]
        [Route("v1/import-template/upload-user-update-department")]
        public async Task<HttpResponseMessage> UploadUserUpdateDepartment(ImportUsersUpdateDepartmentCommand command)
        {
            if (command == null)
            {
                command = new ImportUsersUpdateDepartmentCommand();
                Validate(command);
            }

            if (!ModelState.IsValid)
                return Request.CreateResponse(BadRequest(ModelState));

            var uploadUserImportTemplateResult = await _importTemplateService.ImportUsersUpdateDepartment(command);

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        #endregion
    }
}