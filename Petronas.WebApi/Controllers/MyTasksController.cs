using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MyTask;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel.MyTask;
using Swashbuckle.Swagger.Annotations;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class MyTasksController : BaseController
    {
        private readonly IMyTaskService _myTasksService;
        ///<Summary>
        /// 
        ///</Summary>
        public MyTasksController(IMyTaskService service)
        {
            _myTasksService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/myTasks/count")]
        [SwaggerOperation("CountMyTasks")]
        [SwaggerResponse(200, type: typeof(MyTaskCountViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no myTasks was not found")]
        public async Task<IHttpActionResult> CountMyTasks()
        {
            var filter = new CountMyTaskCommand();

            var myTasks = await _myTasksService.CountAsync(filter);

            if (myTasks == null)
            {
                return NotFound();
            }

            return Ok(myTasks);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/myTasks/filter")]
        [SwaggerOperation("SearchMyTasks")]
        [SwaggerResponse(200, type: typeof(MyTasksViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no myTasks was not found")]
        public async Task<IHttpActionResult> SearchMyTasks([FromBody] SearchMyTaskCommand filter)
        {
            if (filter == null) filter = new SearchMyTaskCommand();

            var myTasks = await _myTasksService.SearchAsync(filter);

            if (myTasks == null)
            {
                return NotFound();
            }

            return Ok(myTasks);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/pending-item/filter")]
        [SwaggerOperation("GetPendingItems")]
        [SwaggerResponse(200, type: typeof(List<MyTaskRemindItemViewModel>))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no myTasks was not found")]
        public async Task<IHttpActionResult> GetPendingItemsAsync([FromBody] SearchCommand command)
        {
            var myTasks = await _myTasksService.GetPendingItemsAsync(command);

            if (myTasks == null)
            {
                return NotFound();
            }

            return Ok(myTasks);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/pending-item/sendEmailReminderTaskInProgress")]
        [SwaggerOperation("SendEmailReminderTaskInProgress")]
        [SwaggerResponse(200, type: typeof(bool))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no myTasks was not found")]
        public async Task<IHttpActionResult> SendEmailReminderTaskInProgress([FromBody] SendEmailReminderTaskInProgressCommand command)
        {
            var myTasks = await _myTasksService.SendEmailReminderTaskInProgressAsync(command);

            return Ok(myTasks);
        }
    }
}
