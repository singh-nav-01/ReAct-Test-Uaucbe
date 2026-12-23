using Petronas.Core.Helpers;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.Attachment;
using Petronas.WebApi.Models;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class AttachmentController : BaseController
    {
        private readonly IAttachmentService _attachmentService;
        ///<Summary>
        /// 
        ///</Summary>
        public AttachmentController(IAttachmentService service)
        {
            _attachmentService = service;
        }

        /// <summary>
        ///  Upload File
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/attachment/uploadDocument")]
        [SwaggerOperation("Upload Document")]
        public async Task<IHttpActionResult> UploadDocument(UploadAttachmentViewModel model)
        {
            // Check if the request contains multipart/form-data.  
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }


            var filename = model.Attachment.Name;
            filename = Path.GetFileName(filename); // Fix for IE
            var documentName = model.DocumentName ?? string.Empty;
            var documentType = model.DocumentType ?? string.Empty;
            var referenceType = model.ReferenceType ?? string.Empty;

            var referenceId = Guid.Empty;
            Guid.TryParse(model.ReferenceId, out referenceId);

            var cmd = new UploadDocumentCommand
            {
                FileName = filename,
                Name = documentName,
                FileExtension = Path.GetExtension(filename),
                FileType = model.Attachment.MediaType,
                FileData = model.Attachment.Buffer,
                Type = documentType,
                ReferenceId = referenceId,
                IsDeletable = true,
                ReferenceType = referenceType
            };

            var result = await _attachmentService.UploadDocument(cmd);
            return Ok(result);
        }

        /// <summary>
        ///  Upload File
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/attachment/uploadDocumentUrl")]
        [SwaggerOperation("Upload Document return link")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UploadDocumentUrl()
        {
            // Check if the request contains multipart/form-data.  
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }

            var provider = await Request.Content.ReadAsMultipartAsync(new InMemoryMultipartFormDataStreamProvider());

            //access files  
            IList<HttpContent> files = provider.Files;

            HttpContent file1 = files[0];

            var filename = file1.Headers.ContentDisposition.FileName.Trim('\"');
            filename = Path.GetFileName(filename); // Fix for IE
            var documentName = provider.FormData["documentName"] ?? string.Empty;
            var documentType = provider.FormData["documentType"] ?? string.Empty;

            Guid? referenceId = null;
            if (!string.IsNullOrEmpty(provider.FormData["referenceId"]))
            {
                referenceId = new Guid(provider.FormData["referenceId"]);
            }

            var cmd = new UploadDocumentCommand
            {
                FileName = filename,
                Name = documentName,
                FileExtension = Path.GetExtension(filename),
                FileType = file1.Headers.ContentType.MediaType,
                FileData = await file1.ReadAsByteArrayAsync(),
                Type = documentType,
                ReferenceId = referenceId,
                IsDeletable = true,
            };

            var result = await _attachmentService.UploadDocument(cmd);

            string serverUrl = CommonHelper.GetServerUrl(Request.RequestUri);
            var rtn = new
            {
                FileName = filename,
                Uploaded = 1,
                Url = string.Format(@"{0}/api/v1/attachment/viewImage/{1}", serverUrl, result)
            };

            return Ok(rtn);
        }

        /// <summary>
        ///  Upload File
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/attachment/uploadLink")]
        [SwaggerOperation("Upload Document")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UploadLink([FromBody] CreateLinkToDocumentViewModel model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UploadLinkToDocumentCommand
            {
                Name = model.DocumentName,
                Type = model.DocumentType,
                URL = model.URL,
                ReferenceId = model.ReferenceId
            };

            var result = await _attachmentService.UploadLinkToDocument(cmd);
            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/attachment/getListAttachment")]
        [SwaggerOperation("Get List Of Document")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> GetListAttachment([FromUri] Guid[] listAttachmentId)
        {
            try
            {
                var command = new GetListAttachmentByListIdCommand()
                {
                    ListAttachmentId = listAttachmentId
                };
                var result = await this._attachmentService.GetListAttachmentByListId(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/attachment/getListAttachmentByFilter")]
        [SwaggerOperation("Get List Of Document By Filter")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> GetListAttachmentByFilter([FromUri] GetListAttachmentByFilterCommand command)
        {
            try
            {
                var result = await this._attachmentService.GetListAttachmentByFilter(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/attachment/{id}")]
        [SwaggerOperation("Get List Of Document")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> DeleteAttachment(Guid id)
        {
            try
            {
                var cmd = new DeleteAttachmentCommand()
                {
                    Id = id
                };
                var result = await this._attachmentService.DeleteAttachment(cmd);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/attachment/download/{id}")]
        [SwaggerOperation("Download Document")]
        public async Task<HttpResponseMessage> DownloadAttachment(Guid id)
        {
            try
            {
                var cmd = new DownloadAttachmentCommand()
                {
                    Id = id
                };
                var attachment = await this._attachmentService.DownloadAttachment(cmd);
                if (attachment == null)
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }
                var stream = new MemoryStream(attachment.ContentFile.ToArray());

                var result = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(stream)
                };

                //Write the memory stream to HttpResponseMessage content
                result.Content.Headers.ContentDisposition =
                                  new ContentDispositionHeaderValue("attachment") { FileName = attachment.FileName };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue(attachment.FileType);
                return result;
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/attachment/viewImage/{id}")]
        [SwaggerOperation("View Image")]
        public async Task<HttpResponseMessage> viewImage(Guid id)
        {
            try
            {
                var cmd = new DownloadAttachmentCommand()
                {
                    Id = id
                };
                var attachment = await this._attachmentService.DownloadAttachment(cmd);
                if (attachment == null)
                {
                    throw new HttpResponseException(HttpStatusCode.NotFound);
                }

                var stream = new MemoryStream(attachment.ContentFile);
                var result = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(stream)
                };

                //Write the memory stream to HttpResponseMessage content
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = attachment.FileName };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue(attachment.FileType);
                return result;
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/attachment/uploadViewDocument")]
        [SwaggerOperation("Upload View Document")]
        public async Task<HttpResponseMessage> UploadViewDocumentAsync(UploadViewDocumentCommand command)
        {
            if (command == null)
            {
                command = new UploadViewDocumentCommand();
                Validate(command);
            }

            if (!ModelState.IsValid)
                return Request.CreateResponse(BadRequest(ModelState));

            var uploadViewDocumentResult = await _attachmentService.UploadViewDocumentAsync(command);
            if (!uploadViewDocumentResult.IsSuccessful)
            {
                return Request.CreateErrorResponse(uploadViewDocumentResult.StatusCode,
                    uploadViewDocumentResult.ErrorMessage);
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        /// <summary>
        /// Trigger migration attachment to Azure
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/attachment/TriggerMigrationAttachmentAzure")]
        [SwaggerOperation("TriggerMigrationAttachmentAzure")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerMigrationAttachmentAzure()
        {
            var cmd = new TriggerMigrationAttachmentAzureCommand();
            var result = await _attachmentService.TriggerMigrationAttachmentAzureAsync(cmd);

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/attachment/getThumbnailAttachment/{id}")]
        public async Task<HttpResponseMessage> GetThumbnailAttachment(Guid id)
        {

            try
            {
                var cmd = new GetThumbnailAttachmentCommand()
                {
                    AttachmentId = id
                };
                var thumbnailViewModel = await this._attachmentService.GetThumbnailAttachment(cmd);
                if (thumbnailViewModel == null || thumbnailViewModel.ThumbnailPhoto == null)
                {
                    return new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Content = null
                    };
                }

                var result = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(new MemoryStream(thumbnailViewModel.ThumbnailPhoto))
                };

                //Write the memory stream to HttpResponseMessage content
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = thumbnailViewModel.FileThumbnailName };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue(thumbnailViewModel.FileType);
                return result;
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }
    }
}
