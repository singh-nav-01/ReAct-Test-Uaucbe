using Petronas.Domain.Commands.Workflow.WorkflowExecution;
using Petronas.Domain.Services.Workflow;
using Swashbuckle.Swagger.Annotations;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers.Workflow
{
    ///<Summary>
    /// 
    ///</Summary>
    public class WorkflowExecutionController : BaseController
    {
        private readonly IWorfklowExecutionService _service;
        ///<Summary>
        /// 
        ///</Summary>
        public WorkflowExecutionController(IWorfklowExecutionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Create WorkflowControl
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new WorkflowControl.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/workflowExecution")]
        [SwaggerOperation("WorkflowExecution")]
        public async Task<IHttpActionResult> Execute([FromBody] WorkflowExecutionCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _service.ExecuteAsync(body);

            return Ok(result);
        }
    }
}