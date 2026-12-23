using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.FindingActionItem;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class SearchFindingHandler : BaseHandler, ICommandHandler<FindingSearchCommand, PaginatedResult<FindingViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        public SearchFindingHandler(IPetronasUnitOfWork unitOfWork,
                        PetronasUserManager userManager,
                        IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public PaginatedResult<FindingViewModel> Execute(FindingSearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<FindingViewModel>> ExecuteAsync(FindingSearchCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.FindingRepository.GetQuery().Where(x => x.UAUCReportId == request.UAUCReportId);
            var uaucReport = unitOfWork.UAUCReportRepository.GetQuery();
            var workflowInstanceQuery = unitOfWork.WorkflowInstanceRepository.GetQuery();
            var workflowStateQuery = unitOfWork.WorkflowStateRepository.GetQuery();

            var currentUser = _signInManager.CurrentUser;
            var isInRoleSystemAdmin = await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.SystemAdministrator);

            var joinedQuery = from q in query
                              join w in workflowInstanceQuery on q.Id equals w.RecordId
                              join s in workflowStateQuery on w.WorkflowStateId equals s.Id
                              join u in uaucReport on q.UAUCReportId equals u.Id
                              select new FindingViewModel()
                              {
                                  Id = q.Id,
                                  Status = s.DisplayName,
                                  FindingDetails = q.FindingDetails,
                                  FindingCategoryId = q.FindingCategoryId,
                                  RunningNumber = q.RunningNumber,
                                  UAUCReportId = q.UAUCReportId,
                                  UAUCReportNo = u.ReportNo,
                                  InsertedAt = q.InsertedAt,
                                  CanDelete = (currentUser.Id == q.InsertedById
                                              && s.InternalName.Equals(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft)) ||
                                              (isInRoleSystemAdmin && s.InternalName.Equals(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft)),
                                  TotalActionItem = q.ActionItems.Count(c => !c.IsDeleted)
                              };


            var totalCount = await joinedQuery.CountAsync();

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {

                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);

            }

            var result = await joinedQuery
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<FindingViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }


    }
}
