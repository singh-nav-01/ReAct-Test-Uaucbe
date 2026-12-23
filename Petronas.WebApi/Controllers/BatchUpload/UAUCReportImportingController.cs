using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.BatchUpload.Upstream;
using Petronas.Domain.Models;
using Petronas.Domain.Models.BatchUpload;
using Petronas.Domain.Services.BatchUpload;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.BatchUpload
{
    ///<Summary>
    /// 
    ///</Summary>
    public class UaucReportImportingController : BaseController
    {
        #region Declarations

        private readonly IUaucReportImportingService _uaucReportImportingService;

        #endregion

        #region Construction
        ///<Summary>
        /// 
        ///</Summary>
        public UaucReportImportingController(IUaucReportImportingService uaucReportImportingService)
        {
            _uaucReportImportingService = uaucReportImportingService;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UaucReportImporting/GenerateChecklist")]
        [SwaggerOperation("UaucReportImporting/GenerateChecklist")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Template was not found")]
        public async Task<HttpResponseMessage> GenerateChecklist(GenerateChecklistCommand request)
        {
            var generateResult = await _uaucReportImportingService.GenerateChecklistAsync(request);

            var stream = new MemoryStream(generateResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = generateResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UaucReportImporting/UploadUaucReport")]
        [SwaggerOperation("UaucReportImporting/GenerateChecklist")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> UploadUaucReport(ImportBatchUploadCommand request)
        {
            var memoryStream = new MemoryStream(request.Attachment.Buffer);
            memoryStream.Position = 0;
            memoryStream.Seek(0, SeekOrigin.Begin);

            var document = IOReader.LoadDocumentByStream(memoryStream);

            ImportingReadCommand command = new ImportingReadCommand(document, "hdfUAUCId");

            var result = await _uaucReportImportingService.ImportingReadAsync(command);

            memoryStream.Dispose();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UaucReportImporting/DownloadError")]
        [SwaggerOperation("UaucReportImporting/DownloadError")]
        [SwaggerResponse(HttpStatusCode.BadRequest, "The template was not found")]
        public async Task<IHttpActionResult> DownLoadError([FromBody] ImportingItem request)
        {
            try
            {
                var dtUAUCReport = new Dictionary<string, string>();

                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.RegisteredUser,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.RegisteredUser);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.PetronasStaff,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PetronasStaff);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Reporter,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Reporter);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Activity,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Activity);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Remark,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Remark);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ActivityPerformedBy,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ActivityPerformedBy);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Company,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Company);
                //dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Department,
                //    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Department);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.OracleCompany,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.OracleCompany);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Location,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Location);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ExactLocation,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ExactLocation);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ObservationDateTime,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ObsDate);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Observation,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Observation);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.CorrectionImmediateAction,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.CorrectionImmediateAction);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Endorser,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Endorser);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.IsUnsafeAct,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.IsUnsafeAct);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.IsUnsafeCondition,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.IsUnsafeCondition);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.SafeAct,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.SafeAct);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Remarks,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Remarks);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.StopWork,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.StopWork);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.SWACategory,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.SWACategory);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.Level,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Level);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.PTWRelated,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PTWRelated);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.PTWNumber,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PTWNumber);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ResumptionAuthorityEmailAddress,
                   Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ResumptionAuthorityEmailAddress);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ErrorMessage,
                    Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ErrorMessage);

                var listImport = request.TemplateBatchImport;
                var ms = new MemoryStream();

                //Export the errors to new excel file
                ExcelHelper.ExportToExcel2(ms, listImport, dtUAUCReport, "Report", true, true);

                HttpResponseMessage httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK);
                httpResponseMessage.Content = new ByteArrayContent(ms.ToArray());
                httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                httpResponseMessage.Content.Headers.ContentDisposition.FileName = request.FileName;

                httpResponseMessage.Content.Headers.Add("x-filename", request.FileName);
                httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                var response = ResponseMessage(httpResponseMessage);

                return response;
            }
            catch (Exception)
            {
                return null;
            }
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UaucReportImporting/SaveSession")]
        [SwaggerOperation("UaucReportImporting/SaveSession")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> SaveSession(string request)
        {
            var session = HttpContext.Current.Session;
            if (session != null)
            {
                session["Test"] = "Test data of session";
            }
            else
            {
                return BadRequest("Session null");
            }

            return Ok();
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/UaucReportImporting/GetSession")]
        [SwaggerOperation("UaucReportImporting/GetSession")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> GetSession()
        {
            var session = HttpContext.Current.Session;

            var result = session["TestSession"].ToString();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/UaucReportImporting/ProceedToImport")]
        [SwaggerOperation("UaucReportImporting/ProceedToImport")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> ProceedToImport(ImportCreateUpdateCommand request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var command = new ImportCreateUpdateCommand
            {
                LstImport = request.LstImport
            };
            var result = await _uaucReportImportingService.ImportCreateUpdateAsync(command);

            return Ok(result);
        }

        #endregion

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/GenerateSapuraEnergyTemplate")]
        [SwaggerOperation("UaucReportImporting/GenerateSapuraEnergyTemplate")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Template was not found")]
        public async Task<HttpResponseMessage> GenerateSapuraEnergyTemplate(GenerateSapuraEnergyTemplateCommand request)
        {

            var generateResult = await _uaucReportImportingService.GenerateSapuraEnergyTemplateAsync(request);

            var stream = new MemoryStream(generateResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = generateResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/GenerateVelestoTemplate")]
        [SwaggerOperation("UaucReportImporting/GenerateVelestoTemplate")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the Template was not found")]
        public async Task<HttpResponseMessage> GenerateVelestoTemplate(GenerateVelestoTemplateCommand request)
        {
            var generateResult = await _uaucReportImportingService.GenerateVelestoTemplateAsync(request);

            var stream = new MemoryStream(generateResult.Content);

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(stream)
            };

            result.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileName = generateResult.FileName };
            result.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeTypeConstants.SpreadSheet);
            return result;

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/UploadSapuraEnergy")]
        [SwaggerOperation("UaucReportImporting/GenerateChecklist")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> UploadSapuraEnergy(ImportSapuraEnergyBatchUploadCommand request)
        {
            var memoryStream = new MemoryStream(request.Attachment.Buffer);
            memoryStream.Position = 0;
            memoryStream.Seek(0, SeekOrigin.Begin);

            var document = IOReader.LoadDocumentByStream(memoryStream);

            var command = new ImportSapuraEnergyCommand(document, "hdfUAUCId")
            {
                ActivityId = request.ActivityId,
                ActivityName = request.ActivityName,
                LocationName = request.LocationName,
                LocationId = request.LocationId,
                ExactLocation = request.ExactLocation,
                EndorserAndResumptionEmail = request.EndorserAndResumptionEmail
            };

            var result = await _uaucReportImportingService.ImportingSapuraEnergyAsync(command);

            memoryStream.Dispose();

            return Ok(result);

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/UploadVelesto")]
        [SwaggerOperation("UaucReportImporting/GenerateChecklist")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> UploadVelesto(ImportVelestoBatchUploadCommand request)
        {

            var memoryStream = new MemoryStream(request.Attachment.Buffer);
            memoryStream.Position = 0;
            memoryStream.Seek(0, SeekOrigin.Begin);

            var document = IOReader.LoadDocumentByStream(memoryStream);

            var command = new ImportVelestoCommand(document, "hdfUAUCId")
            {
                ActivityId = request.ActivityId,
                ActivityName = request.ActivityName,
                LocationName = request.LocationName,
                LocationId = request.LocationId,
                ExactLocation = request.ExactLocation,
                EndorserAndResumptionEmail = request.EndorserAndResumptionEmail,
            };

            var result = await _uaucReportImportingService.ImportingVelestoAsync(command);

            memoryStream.Dispose();

            return Ok(result);
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/ProceedToImportSapuraEnergy")]
        [SwaggerOperation("UaucReportImporting/ProceedToImportSapuraEnergy")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> ProceedToImportSapuraEnergy(ProceedImportSapuraEnergyCommand request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var command = new ProceedImportSapuraEnergyCommand
            {
                LstImport = request.LstImport
            };

            var result = await _uaucReportImportingService.ProceedImportSapuraEnergyAsync(command);

            return Ok(result);

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/ProceedToImportVelesto")]
        [SwaggerOperation("UaucReportImporting/ProceedToImportVelesto")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> ProceedToImportVelesto(ProceedImportVelestoCommand request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            var command = new ProceedImportVelestoCommand
            {
                LstImport = request.LstImport
            };

            var result = await _uaucReportImportingService.ProceedImportVelestoAsync(command);

            return Ok(result);

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/DownloadErrorVelestoTemplate")]
        [SwaggerOperation("UaucReportImporting/DownloadErrorVelestoTemplate")]
        [SwaggerResponse(HttpStatusCode.BadRequest, "The template was not found")]
        public async Task<IHttpActionResult> DownloadErrorVelestoTemplate([FromBody] ImportItemVelesto request)
        {
            try
            {
                var dtUAUCReport = new Dictionary<string, string>();

                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Seq, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Seq);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.HazardId, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HazardId);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.HazardDate, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HazardDate);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Description, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Description);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.ImmediateAction, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.ImmediateAction);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Company, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Company);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Category, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Category);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.SubCategory, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.SubCategory);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.IsTofs, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.IsTofs);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.StopWork, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.StopWork);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.HaveSailInr, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HaveSailInr);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Condition, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnnDataVelesto.Status, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Status);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ErrorMessage, Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ErrorMessage);

                var listImport = request.TemplateBatchImport;
                //listImport = listImport.AsEnumerable().Where(i => i.RegisteredUser != null).ToList();
                var ms = new MemoryStream();

                //Export the errors to new excel file
                ExcelHelper.ExportToExcel2(ms, listImport, dtUAUCReport, "Velesto", true, true);

                HttpResponseMessage httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK);
                httpResponseMessage.Content = new ByteArrayContent(ms.ToArray());
                httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                httpResponseMessage.Content.Headers.ContentDisposition.FileName = request.FileName;

                httpResponseMessage.Content.Headers.Add("x-filename", request.FileName);
                httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                var response = ResponseMessage(httpResponseMessage);

                return response;
            }
            catch (Exception)
            {
                return null;
            }

        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("v1/UaucReportImporting/DownloadErrorSapuraEnergyTemplate")]
        [SwaggerOperation("UaucReportImporting/DownloadErrorSapuraEnergyTemplate")]
        [SwaggerResponse(HttpStatusCode.BadRequest, "The template was not found")]
        public async Task<IHttpActionResult> DownloadErrorSapuraEnergyTemplate([FromBody] ImportItemSapuraEnergy request)
        {
            try
            {
                var dtUAUCReport = new Dictionary<string, string>()
                {
                };

                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.Status, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Status);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.Rig, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Rig);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.RecordNo, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.RecordNo);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.WeekNo, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.WeekNo);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.ObservationDate, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ObservationDate);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.Age, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Age);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.PositiveorHazard, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.PositiveorHazard);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.HazardType, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardType);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.HazardClass, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardClass);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.Observer, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Observer);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.Department, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Department);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.GoodSpot, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.GoodSpot);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.StopWorkAuthorityUsed, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.StopWorkAuthorityUsed);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.DescriptionofPositiveorHazardObservations, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.DescriptionOfPositive);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.DescriptionofActionsTaken, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionsTaken);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.HazardCategories, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardCategories);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.ActionParty, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionParty);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.CompletionDate, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.CompletionDate);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnDataSapuraEnergy.CommentsFeedback, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.CommentsFeedback);
                dtUAUCReport.Add(Constant.UAUC.ExcelTemplateImporting.ColumnData.ErrorMessage, Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ErrorMessage);

                var listImport = request.TemplateBatchImport;
                //listImport = listImport.AsEnumerable().Where(i => i.RegisteredUser != null).ToList();
                var ms = new MemoryStream();

                //Export the errors to new excel file
                ExcelHelper.ExportToExcel2(ms, listImport, dtUAUCReport, "SapuraEnergy", true, true);

                HttpResponseMessage httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK);
                httpResponseMessage.Content = new ByteArrayContent(ms.ToArray());
                httpResponseMessage.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                httpResponseMessage.Content.Headers.ContentDisposition.FileName = request.FileName;

                httpResponseMessage.Content.Headers.Add("x-filename", request.FileName);
                httpResponseMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

                var response = ResponseMessage(httpResponseMessage);

                return response;
            }
            catch (Exception)
            {
                return null;
            }

        }
    }
}
