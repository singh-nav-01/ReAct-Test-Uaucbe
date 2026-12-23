using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/NearRepeat")]
    public class NearRepeatController : BaseController
    {
        private readonly INearRepeatService _nearRepeatService;

        ///<Summary>
        /// 
        ///</Summary>
        public NearRepeatController(INearRepeatService nearRepeatService)
        {
            _nearRepeatService = nearRepeatService;
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDonutChart")]
        [SwaggerOperation("GetNearRepeatDonutChart")]
        [SwaggerResponse(200, type: typeof(NearRepeatDonutChartViewModel))]
        public async Task<IHttpActionResult> GetDonutChartAsync([FromUri] GetNearRepeatDonutChartCommand request)
        {
            if (request == null) request = new GetNearRepeatDonutChartCommand();

            var result = await _nearRepeatService.GetDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetParentChecklist")]
        [SwaggerOperation("GetNearRepeatParentChecklist")]
        [SwaggerResponse(200, type: typeof(NearRepeatParentCheclistViewModel))]
        public async Task<IHttpActionResult> GetParentChecklistAsync([FromUri] GetNearRepeatParentChecklistCommand request)
        {
            if (request == null) request = new GetNearRepeatParentChecklistCommand();

            var result = await _nearRepeatService.GetParentChecklistAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTab")]
        [SwaggerOperation("GetNearRepeatTab")]
        [SwaggerResponse(200, type: typeof(List<NearRepeatTabViewModel>))]
        public async Task<IHttpActionResult> GetTabAsync([FromUri] GetNearRepeatTabCommand request)
        {
            if (request == null) request = new GetNearRepeatTabCommand();

            var result = await _nearRepeatService.GetTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetObservationLocation")]
        [SwaggerOperation("GetNearRepeatObservationLocation")]
        [SwaggerResponse(200, type: typeof(List<ObservationLocationModel>))]
        public async Task<IHttpActionResult> GetObservationLocationAsync([FromUri] GetNearRepeatObservationLocationCommand request)
        {
            if (request == null) request = new GetNearRepeatObservationLocationCommand();

            var result = await _nearRepeatService.GetObservationLocationAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchNearRepeat")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<NearRepeatItemViewModel>))]
        public async Task<IHttpActionResult> SearchAsync([FromBody] SearchNearRepeatCommand command)
        {
            var result = await _nearRepeatService.SearchAsync(command);
            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetTabByObservation")]
        [SwaggerOperation("GetNearRepeatTabByObservation")]
        [SwaggerResponse(200, type: typeof(List<NearRepeatTabByObservationViewModel>))]
        public async Task<IHttpActionResult> GetNearRepeatTabForOPUAsync([FromUri] GetNearRepeatTabByObservationCommand request)
        {
            if (request == null) request = new GetNearRepeatTabByObservationCommand();

            var result = await _nearRepeatService.GetNearRepeatTabForOPUAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetLineChart")]
        [SwaggerOperation("GetNearRepeatLineChart")]
        [SwaggerResponse(200, type: typeof(NearRepeatLineChartViewModel))]
        public async Task<IHttpActionResult> GetLineChartAsync([FromUri] GetNearRepeatLineChartCommand request)
        {
            if (request == null) request = new GetNearRepeatLineChartCommand();

            var result = await _nearRepeatService.GetLineChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetPotentialInident")]
        [SwaggerOperation("GetNearRepeatOpuPotentialInident")]
        [SwaggerResponse(200, type: typeof(NearRepeatOpuPotentialInidentViewModel))]
        public async Task<IHttpActionResult> GetPotentialInidentAsync([FromUri] GetNearRepeatPotentialInidentCommand request)
        {
            if (request == null) request = new GetNearRepeatPotentialInidentCommand();

            var result = await _nearRepeatService.GetPotentialInidentAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetHazard")]
        [SwaggerOperation("GetNearRepeatHazard")]
        [SwaggerResponse(200, type: typeof(NearRepeatHazardViewModel))]
        public async Task<IHttpActionResult> GetHazardAsync([FromUri] GetNearRepeatHazardCommand request)
        {
            if (request == null) request = new GetNearRepeatHazardCommand();

            var result = await _nearRepeatService.GetHazardAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDuplicateDonutChart")]
        [SwaggerOperation("GetDuplicateDonutChart")]
        [SwaggerResponse(200, type: typeof(NearRepeatDuplicateDonutChartViewModel))]
        public async Task<IHttpActionResult> GetDuplicateDonutChartAsync([FromUri] GetNearRepeatDuplicateDonutChartCommand request)
        {
            if (request == null) request = new GetNearRepeatDuplicateDonutChartCommand();

            var result = await _nearRepeatService.GetDuplicateDonutChartAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("GetDuplicateParentChecklist")]
        [SwaggerOperation("GetNearRepeatDuplicateParentChecklist")]
        [SwaggerResponse(200, type: typeof(NearRepeatDuplicateParentCheclistViewModel))]
        public async Task<IHttpActionResult> GetDuplicateParentChecklistAsync([FromUri] GetNearRepeatDuplicateParentChecklistCommand request)
        {
            if (request == null) request = new GetNearRepeatDuplicateParentChecklistCommand();

            var result = await _nearRepeatService.GetDuplicateParentChecklistAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDuplicateTab")]
        [SwaggerOperation("GetDuplicateTab")]
        [SwaggerResponse(200, type: typeof(List<NearRepeatDuplicateTabViewModel>))]
        public async Task<IHttpActionResult> GetDuplicateTabAsync([FromUri] GetNearRepeatDuplicateTabCommand request)
        {
            if (request == null) request = new GetNearRepeatDuplicateTabCommand();

            var result = await _nearRepeatService.GetDuplicateTabAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDuplicateObservationLocation")]
        [SwaggerOperation("GetDuplicateObservationLocation")]
        [SwaggerResponse(200, type: typeof(List<ObservationLocationModel>))]
        public async Task<IHttpActionResult> GetDuplicateObservationLocationAsync([FromUri] GetNearRepeatDuplicateObservationLocationCommand request)
        {
            if (request == null) request = new GetNearRepeatDuplicateObservationLocationCommand();

            var result = await _nearRepeatService.GetDuplicateObservationLocationAsync(request);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("DuplicateFilter")]
        [SwaggerOperation("SearchNearRepeatDuplicate")]
        [SwaggerResponse(200, type: typeof(PaginatedResult<NearRepeatDuplicateItemViewModel>))]
        public async Task<IHttpActionResult> SearchDuplicateAsync([FromBody] SearchNearRepeatDuplicateCommand request)
        {
            var result = await _nearRepeatService.SearchDuplicateAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Export Excel Near Repeat
        /// </summary>
        [HttpGet]
        [Route("ExportExcel")]
        [SwaggerOperation("exportExcelNearRepeat")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelNearRepeatAsync([FromUri] NearRepeatExportExcelCommand command)
        {
            var exportModel = await _nearRepeatService.ExportExcelNearRepeatAsync(command);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }

        /// <summary>
        /// Export Excel Hazard
        /// </summary>
        [HttpGet]
        [Route("ExportExcelDuplicate")]
        [SwaggerOperation("exportExcelDuplicate")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelDuplicateAsync([FromUri] NearRepeatDuplicateExportExcelCommand command)
        {
            var exportModel = await _nearRepeatService.ExportExcelDuplicateAsync(command);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }

        /// <summary>
        /// Export Excel Near Repeat Multiple Tabs
        /// </summary>
        [HttpPost]
        [Route("ExportExcelMultipleTab")]
        [SwaggerOperation("exportExcelNearRepeat")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelNearRepeatMultipleTabAsync([FromBody] NearRepeatExportMultipleTabExcelCommand command)
        {
            var exportModel = await _nearRepeatService.ExportExcelNearRepeatMultipleTabAsync(command);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }

        /// <summary>
        /// Export Excel Near Repeat Multiple Tabs
        /// </summary>
        [HttpPost]
        [Route("ExportExcelDuplicateMultipleTab")]
        [SwaggerOperation("exportExcelNearRepeat")]
        [SwaggerResponse(200, type: typeof(HttpResponseMessage))]
        public async Task<HttpResponseMessage> ExportExcelDuplicateMultipleTabAsync([FromBody] DuplicateExportMultipleTabExcelCommand command)
        {
            var exportModel = await _nearRepeatService.ExportExcelDuplicateMultipleTabAsync(command);
            if (exportModel == null || string.IsNullOrEmpty(exportModel.FileName) || exportModel.FileStream == null)
                throw new Exception("Not found");

            var result = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StreamContent(exportModel.FileStream)
            };

            result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = exportModel.FileName };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(exportModel.FileName));
            result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
            return result;
        }
    }
}
