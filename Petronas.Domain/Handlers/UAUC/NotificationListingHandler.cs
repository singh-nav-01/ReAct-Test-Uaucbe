using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    class NotificationListingHandler : BaseHandler, ICommandHandler<NotificationListingCommand, PaginatedResult<UaucReportViewNotificationModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        public NotificationListingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public async Task<PaginatedResult<UaucReportViewNotificationModel>> ExecuteAsync(NotificationListingCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds;
            var currentUser = _signInManager.CurrentUser;
            var pageIndex = request.PageNumber;

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Where(c => opuId.Contains(c.MDEnterpriseId) && c.InsertedById == currentUser.Id);

            var workflowHistory = unitOfWork.WorkflowHistoryRepository.GetQuery()
                .Where(d => d.IsMarkedAsDelete.Value != true);

            var joinedQuery = from wlh in workflowHistory
                              join q in query on wlh.RecordId equals q.Id
                              select new UaucReportViewNotificationModel()
                              {
                                  Id = q.Id,
                                  WorkFlowHistoryId = wlh.Id,
                                  Observation = q.Observation,
                                  HazardClassification = q.HazardClassification,
                                  IncidentDate = wlh.InsertedAt,
                                  Status = wlh.ToState,
                                  Remark = wlh.Remark,
                                  LocationName = q.Location.Name,
                                  InsertedAt = q.InsertedAt,
                                  IsMarkedAsRead = wlh.IsMarkedAsRead != null ? wlh.IsMarkedAsRead : false
                              };

            if (!string.IsNullOrEmpty(request.ReportHazardClassification))
            {
                joinedQuery = joinedQuery.Where(rp => rp.HazardClassification.Equals(request.ReportHazardClassification));
            }

            if (!string.IsNullOrEmpty(request.ReportCurrentStatus))
            {
                joinedQuery = joinedQuery.Where(rp => rp.Status.Equals(request.ReportCurrentStatus));
            }

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.IncidentDate);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = await joinedQuery
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var totalCount = await joinedQuery.CountAsync();

            return new PaginatedResult<UaucReportViewNotificationModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
