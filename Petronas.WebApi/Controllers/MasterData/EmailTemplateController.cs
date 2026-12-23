using Petronas.Core.Common;
using Petronas.Core.ViewModel;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.EmailTemplate;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.MasterData
{
    ///<Summary>
    /// 
    ///</Summary>
    [RoutePrefix("v1/emailTemplate")]
    public class EmailTemplateController : BaseController
    {
        private readonly IEmailTemplateService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public EmailTemplateController(IEmailTemplateService service)
        {
            _service = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("filter")]
        [SwaggerOperation("SearchEmailTemplate")]
        [SwaggerResponse(200, type: typeof(EmailTemplateViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no emailTemplate was not found")]
        public async Task<IHttpActionResult> Search([FromBody] SearchCommand filter)
        {
            var result = await _service.SearchAsync(filter);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("GetAllEmailTemplate")]
        [SwaggerOperation("GetAllEmailTemplate")]
        [SwaggerResponse(200, type: typeof(EmailTemplateViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no emailTemplate was not found")]
        public async Task<IHttpActionResult> GetAll([FromBody] SearchCommand filter)
        {
            var items = await _service.GetAllAsync(filter);

            if (items == null)
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(items.Select(p => new BaseKeyValueViewModel
            {
                Key = p.Id,
                Value = p.Name
            }).ToList());

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route]
        [SwaggerOperation("SearchEmailTemplate")]
        [SwaggerResponse(200, type: typeof(EmailTemplateViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no emailTemplate was not found")]
        public async Task<IHttpActionResult> Search(
            [FromUri] string keyword = "",
            [FromUri] bool includeInactive = false,
            [FromUri] bool? isActive = null,
            [FromUri] int pageNumber = 1,
            [FromUri] int pageSize = 20)
        {
            var cmd = new SearchCommand
            {
                Keyword = keyword,
                IncludeInactive = includeInactive,
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsActive = isActive
            };

            var result = await _service.SearchAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("{id}")]
        [SwaggerOperation("GetEmailTemplate")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the emailTemplate was not found")]
        public async Task<IHttpActionResult> Get(Guid id, [FromUri] bool includeInactive = true)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _service.GetAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("{id}")]
        [SwaggerOperation("DeleteEmailTemplateById")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteById(Guid id)
        {
            var cmd = new DeleteEmailTemplateByIdCommand
            {
                Id = id
            };

            var isSuccess = await _service.DeleteByIdAsync(cmd);

            if (!isSuccess)
            {
                return NotFound();
            }

            return Ok(true);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route]
        [SwaggerOperation("createEmailTemplate")]
        public async Task<IHttpActionResult> Create([FromBody] CreateEmailTemplateCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _service.CreateAsync(model);

            return Ok(isSuccess);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPut]
        [Route]
        [SwaggerOperation("UpdateEmailTemplate")]
        public async Task<IHttpActionResult> Update([FromBody] UpdateEmailTemplateCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var isSuccess = await _service.UpdateAsync(model);

            return Ok(isSuccess);
        }
    }
}
