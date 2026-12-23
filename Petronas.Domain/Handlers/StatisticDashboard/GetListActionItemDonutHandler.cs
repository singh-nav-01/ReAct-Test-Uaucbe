using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetListActionItemDonutHandler : BaseStatisticDashboardHandler, ICommandHandler<GetListActionItemDoughnutCommand, PaginatedResult<ActionItemViewModel>>
    {
        public GetListActionItemDonutHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {

        }

        public async Task<PaginatedResult<ActionItemViewModel>> ExecuteAsync(
            GetListActionItemDoughnutCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    ReportId = d.Id,
                    Status = d.Status,
                    IsStaff = d.IsStaff,
                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsNearMiss = d.IsNearMiss,
                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request, false);

            var userQuery = unitOfWork.UserRepository.GetQuery(true);
            var uaucQuery = unitOfWork.UAUCReportRepository.GetQuery();

            var actionItemQuery = unitOfWork.ActionItemRepository.GetQuery(act => act.Finding != null &&
                !act.Finding.IsDeleted);

            var lstClosedStatus = new List<string>()
            {
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled,
            };

            DateTime? endDate = null;
            if (request.EndDate.HasValue)
            {
                endDate = request.EndDate.Value.AddDays(1);
            }

            switch (request.Status)
            {
                case Constant.UAUC.DoughnutChartStatus.Overdue:
                    actionItemQuery = actionItemQuery.Where(t =>
                        !lstClosedStatus.Contains(t.Status) && t.DueDate < request.StartDate);
                    break;
                case Constant.UAUC.DoughnutChartStatus.Open:
                    actionItemQuery = actionItemQuery.Where(t =>
                        !lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
                case Constant.UAUC.DoughnutChartStatus.Closed:
                    actionItemQuery = actionItemQuery.Where(t =>
                        lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
                default:
                    actionItemQuery = actionItemQuery.Where(t =>
                        (!lstClosedStatus.Contains(t.Status) && t.DueDate < endDate) ||
                        lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate &&
                        t.DueDate < endDate);
                    break;
            }

            var joinedQuery = from a in actionItemQuery
                              join u in query on a.UAUCReportId equals u.ReportId
                              join report in uaucQuery on a.UAUCReportId equals report.Id
                              join p in userQuery on a.ActionPartyId equals p.Id into temp4
                              from p in temp4.DefaultIfEmpty()
                              join v in userQuery on a.ActionVerifierId equals v.Id into temp5
                              from v in temp5.DefaultIfEmpty()
                              select new ActionItemViewModel()
                              {
                                  Id = a.Id,
                                  ActionStatus = a.Status,
                                  ActionDescription = a.ActionDescription,
                                  RunningNumber = a.RunningNumber,
                                  UAUCReportNo = report.ReportNo,
                                  DueDate = a.DueDate,
                                  ActionVerifierDisplayName = a.ActionVerifierId != null ? v.DisplayName : string.Empty,
                                  ActionPartyDisplayName = a.ActionPartyId != null ? p.DisplayName : string.Empty,
                                  InsertedAt = a.InsertedAt,
                                  ActionParty = p != null ? new PopupObserverViewModel()
                                  {
                                      Name = p.DisplayName,
                                      UserId = p.Id,
                                      HasImage = p.ThumbnailPhoto != null
                                  } : null,
                                  ActionVerifier = v != null ? new PopupObserverViewModel()
                                  {
                                      Name = v.DisplayName,
                                      UserId = v.Id,
                                      HasImage = v.ThumbnailPhoto != null
                                  } : null,
                              };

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

            if (!request.IsExport)
            {
                joinedQuery = joinedQuery
                    .Skip(request.PageNumber * request.PageSize)
                    .Take(request.PageSize);
            }

            var result = await joinedQuery.ToListAsync();

            return new PaginatedResult<ActionItemViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
