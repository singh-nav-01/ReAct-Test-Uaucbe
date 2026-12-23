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
    public class SearchActionItemHandler : BaseHandler, ICommandHandler<ActionItemSearchCommand, PaginatedResult<ActionItemViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        public SearchActionItemHandler(IPetronasUnitOfWork unitOfWork,
                        PetronasUserManager userManager,
                        IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public PaginatedResult<ActionItemViewModel> Execute(ActionItemSearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<ActionItemViewModel>> ExecuteAsync(ActionItemSearchCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.ActionItemRepository.GetQuery();

            if (request.UAUCReportId.HasValue)
            {
                query = query.Where(t => t.UAUCReportId == request.UAUCReportId.Value);
            }

            var workflowInstanceQuery = unitOfWork.WorkflowInstanceRepository.GetQuery();
            var workflowStateQuery = unitOfWork.WorkflowStateRepository.GetQuery();
            var uaucReport = unitOfWork.UAUCReportRepository.GetQuery();
            var priority = unitOfWork.PriorityRepository.GetQuery();
            var completedStatus = unitOfWork.EnumerationItemRepository.GetQuery(true);
            var userQuery = unitOfWork.UserRepository.GetQuery();
            var findings = unitOfWork.FindingRepository.GetQuery();

            var currentUser = _signInManager.CurrentUser;
            var isInRoleSystemAdmin =
                await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.SystemAdministrator);

            var joinedQuery = from q in query
                              join f in findings on q.FindingId equals f.Id
                              join u in uaucReport on q.UAUCReportId equals u.Id
                              join w in workflowInstanceQuery on q.Id equals w.RecordId into temp
                              from t in temp.DefaultIfEmpty()
                              join s in workflowStateQuery on t.WorkflowStateId equals s.Id into temp2
                              from s in temp2.DefaultIfEmpty()
                              join pr in priority on q.PriorityId equals pr.Id into temp5
                              from pr in temp5.DefaultIfEmpty()
                              join cs in completedStatus on q.CompletionStatusId equals cs.Id
                              join v in userQuery on q.ActionVerifierId equals v.Id into temp3
                              from v in temp3.DefaultIfEmpty()
                              join p in userQuery on q.ActionPartyId equals p.Id into temp4
                              from p in temp4.DefaultIfEmpty()
                              select new ActionItemViewModel()
                              {
                                  Id = q.Id,
                                  ActionStatus = s.DisplayName,
                                  CompletionStatus = cs.Name,
                                  ActionDescription = q.ActionDescription,
                                  ActionItemPriorityId = q.PriorityId,
                                  RunningNumber = q.RunningNumber,
                                  UAUCReportId = q.UAUCReportId,
                                  UAUCReportNo = u.ReportNo,
                                  DueDate = q.DueDate,
                                  RevisedDueDate = q.RevisedDueDate,
                                  ActionVerifierId = q.ActionVerifierId,
                                  PriorityDisplay = pr != null ? pr.Name : string.Empty,
                                  ActionVerifierDisplayName = q.ActionVerifierId != null ? v.DisplayName : string.Empty,
                                  ActionPartyId = q.ActionPartyId,
                                  ActionPartyDisplayName = q.ActionPartyId != null ? p.DisplayName : string.Empty,
                                  CanDelete = (currentUser.Id == q.InsertedById
                                               && s.InternalName.Equals(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus
                                                   .Draft)) ||
                                              (isInRoleSystemAdmin &&
                                               s.InternalName.Equals(Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft)),
                                  InsertedAt = q.InsertedAt,
                                  FindingRunningNumber = f.RunningNumber,
                              };



            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {

                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            }
            else
            {
                if (request.OrderBy == Constant.UserRole.UAUCReporter)
                {
                    request.OrderBy = Constant.UserRole.UAUCReporter;
                }

                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var totalCount = await joinedQuery.CountAsync();
            var result = await joinedQuery
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<ActionItemViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }


    }
}
