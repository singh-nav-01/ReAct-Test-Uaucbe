using Autofac;
using Petronas.Core.Common;
using Petronas.Core.ViewModel;
using Petronas.Domain.Commands.Workflow.CommonData;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services.Workflow;
using Petronas.Workflow.Base;
using Swashbuckle.Swagger.Annotations;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Workflow
{
    ///<Summary>
    /// 
    ///</Summary>
    public class CommonDataController : BaseController
    {
        private readonly ICommonDataService _commonDataService;
        private readonly IComponentContext _container;
        ///<Summary>
        /// 
        ///</Summary>
        public CommonDataController(ICommonDataService service, IComponentContext container)
        {
            _commonDataService = service;
            _container = container;
        }

        /// <summary>
        /// ListCustomImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No ListCustomImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/ListCustomImplementation")]
        [SwaggerOperation("ListCustomImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no WorkflowControl was not found")]
        public async Task<IHttpActionResult> ListCustomImplementation(ListCustomImplementationCommand filter)
        {
            var data = await _commonDataService.ListCustomImplementation(filter);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        /// <summary>
        /// RetrieveAllActorImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllActorImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllActorImplementation")]
        [SwaggerOperation("RetrieveAllActorImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllActorImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllActorImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowActorBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllCommandImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllCommandImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllCommandImplementation")]
        [SwaggerOperation("RetrieveAllCommandImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllCommandImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllCommandImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowStateCommandBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllStateImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllStateImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllStateImplementation")]
        [SwaggerOperation("RetrieveAllStateImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllStateImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllStateImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowStateBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllControlImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllControlImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllControlImplementation")]
        [SwaggerOperation("RetrieveAllControlImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllControlImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllControlImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowControlBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllParameterImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllParameterImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllParameterImplementation")]
        [SwaggerOperation("RetrieveAllParameterImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllParameterImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllParameterImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowParamBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllTaskImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllTaskImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllTaskImplementation")]
        [SwaggerOperation("RetrieveAllTaskImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllTaskImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllTaskImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowTaskBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }

        /// <summary>
        /// RetrieveAllEmailImplementation
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        /// <response code="404">No RetrieveAllEmailImplementation found</response>
        [HttpPost]
        [Route("v1/commonData/RetrieveAllEmailImplementation")]
        [SwaggerOperation("RetrieveAllEmailImplementation")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no RetrieveAllEmailImplementation was not found")]
        public virtual IHttpActionResult RetrieveAllEmailImplementation()
        {
            var data = _container.Resolve<IEnumerable<WorkflowEmailBase>>().Select(s => s.GetType().ToString());
            var enumerable = data as string[] ?? data.ToArray();

            if (!enumerable.Any())
            {
                return NotFound();
            }

            var result = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            result.AddRange(enumerable.Select(p => new BaseKeyValueViewModel() { Key = p, Value = p }).ToList());

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/commonData/GetEnumDropdownlist")]
        [SwaggerOperation("GetEnumDropdownlist")]
        [SwaggerResponse(200, type: typeof(string))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no GetEnumDropdownlist was not found")]
        public virtual IHttpActionResult GetEnumDropdownlist(GetEnumDropdownlistCommand enumType)
        {
            var result = EnumHelper.GetListEnumKeyValue(enumType.EnumType);

            var data = new List<BaseKeyValueViewModel>
            {
                new BaseKeyValueViewModel()
                {
                    Key = string.Empty,
                    Value = Constant.PleaseSelect
                }
            };

            data.AddRange(result);

            return Ok(data);
        }

    }
}