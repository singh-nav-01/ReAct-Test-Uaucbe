using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Infrastructure.DapperRepo;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MyTask;
using Petronas.Domain.ViewModel.MyTask;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MyTask
{
    public class CountMyTaskHandler : BaseHandler, ICommandHandler<CountMyTaskCommand, MyTaskCountViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly TaskRepository _taskRepository;

        public CountMyTaskHandler(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork, TaskRepository taskRepository) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            this._taskRepository = taskRepository;
        }

        public async Task<MyTaskCountViewModel> ExecuteAsync(CountMyTaskCommand request)
        {
            var today = DateTime.Today;
            var tasks = await _taskRepository.GetTasks(_signInManager.CurrentUserId);

            var countInProgress = await _taskRepository.GetInprogressTasks(_signInManager.CurrentUserId);

            var result = new MyTaskCountViewModel()
            {
                CountAllTask = tasks.Count(),
                CountPendingTask = tasks.Count(d => (!d.DueDate.HasValue || d.DueDate >= today)
                        && d.Status != Constant.TaskStatus.Completed),
                CountOverdueTask = tasks.Count(d => d.DueDate.HasValue && d.DueDate < today
                        && d.Status != Constant.TaskStatus.Completed),
                CountInProgress = countInProgress,
            };

            return result;
        }
    }
}
