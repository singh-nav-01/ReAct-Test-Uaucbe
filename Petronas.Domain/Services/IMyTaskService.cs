using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MyTask;
using Petronas.Domain.ViewModel.MyTask;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMyTaskService
    {
        Task<MyTaskCountViewModel> CountAsync(CountMyTaskCommand request);
        Task<PaginatedResult<MyTasksViewModel>> SearchAsync(SearchMyTaskCommand request);
        Task<PaginatedResult<MyTaskRemindItemViewModel>> GetPendingItemsAsync(SearchCommand request);
        Task<bool> SendEmailReminderTaskInProgressAsync(SendEmailReminderTaskInProgressCommand request);
    }
}
