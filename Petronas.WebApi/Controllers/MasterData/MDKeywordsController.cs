using Petronas.Core.Helpers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.MasterData.Keywords;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using Swashbuckle.Swagger.Annotations;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;


namespace Petronas.WebApi.Controllers.MasterData
{
    [RoutePrefix("v1/mdKeywords")]
    public class MDKeywordsController : BaseController
    {
        private readonly IMDKeywordsService _mdKeywordsService;
        ///<Summary>
        /// 
        ///</Summary>
        public MDKeywordsController(IMDKeywordsService service)
        {
            _mdKeywordsService = service;
        }

        [HttpPost]
        [Route("createMDKeyword")]
        [SwaggerOperation("CreateMDKeyword")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreateUpdateMDKeyword([FromBody] CreateMDKeywordsCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdKeywordsService.CreateAsync(body);

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("updateMDKeyword")]
        [SwaggerOperation("UpdateMDKeyword")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateMDKeyword([FromBody] UpdateMDKeywordsCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var mdLocation = await _mdKeywordsService.UpdateAsync(body);

            return Ok(mdLocation);
        }

        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetMdKeyword")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the mdLocation was not found")]
        public async Task<IHttpActionResult> GetMdKeyword(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var mdLocation = await _mdKeywordsService.GetAsync(cmd);

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }

        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchMDLocations")]
        [SwaggerResponse(200, type: typeof(MDKeywordsViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no mdLocation was not found")]
        public async Task<IHttpActionResult> SearchFilterMDKeywords([FromBody] SearchCommand filter)
        {
            var mdLocations = await _mdKeywordsService.SearchAsync(filter);

            if (mdLocations == null)
            {
                return NotFound();
            }

            return Ok(mdLocations);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("importExcelKeywords")]
        [SwaggerOperation("UploadMdKeyword")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> ImportExcelKeywordsMdKeyword(ImportBatchUploadCommand request)
        {

            var memoryStream = new MemoryStream(request.Attachment.Buffer);
            memoryStream.Position = 0;
            memoryStream.Seek(0, SeekOrigin.Begin);

            var document = IOReader.LoadDocumentByStream(memoryStream);

            ImportingReadCommand command = new ImportingReadCommand(document, null);

            var result = _mdKeywordsService.ImportingReadAsync(command).Result;

            memoryStream.Dispose();


            return Ok(result);

        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("getAllMdKeyword")]
        [SwaggerOperation("GetAllMdKeyword")]
        [SwaggerResponse(HttpStatusCode.UnsupportedMediaType, "The template was not found")]
        public async Task<IHttpActionResult> SearchMdKeyword(SearchMdKeywordCommand request)
        {

            var mdLocation = await _mdKeywordsService.GetAllMdKeywordAsync(new SearchMdKeywordCommand());

            if (mdLocation == null)
            {
                return NotFound();
            }

            return Ok(mdLocation);
        }
    }
}
