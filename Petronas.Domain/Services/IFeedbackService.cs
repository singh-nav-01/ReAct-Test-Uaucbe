using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Feedback;
using Petronas.Domain.ViewModel.Feedback;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IFeedbackService
    {
        Task<FeedbackDto> Create(FeedbackCreateCommand command);
        Task<PaginatedResult<FeedbackDto>> Search(FeedbackSearchQuery request);
        Task<ExportExcelFeedbackViewModel> ExportExcelFeedBackAsync(ExportExcelFeedbackCommand command);
        Task<bool> ReviewInFeedbackAsync(ReviewInFeedbackCommand request);
        Task<int> GetNotificationFeedbackAsync(GetNotificationFeedbackCommand request);
    }
}
