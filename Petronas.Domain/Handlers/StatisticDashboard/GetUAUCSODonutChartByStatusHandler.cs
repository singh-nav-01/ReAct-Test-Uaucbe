using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetUAUCSODonutChartByStatusHandler : BaseStatisticDashboardHandler, ICommandHandler<GetUAUCSODonutChartByStatusCommand, List<UAUCSODonutChartByStatusViewModel>>
    {
        public GetUAUCSODonutChartByStatusHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {

        }

        public async Task<List<UAUCSODonutChartByStatusViewModel>> ExecuteAsync(
            GetUAUCSODonutChartByStatusCommand request)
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

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm,
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request, false);

            var actionItems = unitOfWork.ActionItemRepository.GetQuery(act => act.Finding != null &&
                                                                              !act.Finding.IsDeleted)
                .Join(query, act => act.UAUCReportId, r => r.ReportId, (act, f) => act)
                .Select(x => new
                {
                    x.Id,
                    x.DueDate,
                    x.Status
                }).ToList();

            var lstClosedStatus = new List<string>()
            {
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
                Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled
            };

            DateTime? endDate = null;
            if (request.EndDate.HasValue)
            {
                endDate = request.EndDate.Value.AddDays(1);
            }

            var overDueCount =
                actionItems.Count(t => !lstClosedStatus.Contains(t.Status) && t.DueDate < request.StartDate);
            var openCount = actionItems.Count(t =>
                !lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate && t.DueDate < endDate);

            var actionItemClosed = actionItems.Count(t =>
                lstClosedStatus.Contains(t.Status) && t.DueDate >= request.StartDate && t.DueDate < endDate);


            var total = overDueCount + openCount + actionItemClosed;
            var overDueTitle = total > 0
                ? $"{overDueCount} ({((double)overDueCount / total * 100):F1}%)"
                : $"{overDueCount}";
            var openTitle = total > 0 ? $"{openCount} ({((double)openCount / total * 100):F1}%)" : $"{openCount}";
            var closedTitle =
                total > 0
                    ? $"{actionItemClosed} ({((double)actionItemClosed / total * 100):F1}%)"
                    : $"{actionItemClosed}";

            var result = new List<UAUCSODonutChartByStatusViewModel>() { };
            result.Add(new UAUCSODonutChartByStatusViewModel()
            {
                Name = "Overdue",
                Color = "#134a9a",
                Value = overDueCount,
                Title = overDueTitle
            });

            result.Add(new UAUCSODonutChartByStatusViewModel()
            {
                Name = "Open",
                Color = "#04bac9",
                Value = openCount,
                Title = openTitle
            });

            result.Add(new UAUCSODonutChartByStatusViewModel()
            {
                Name = "Closed",
                Color = "#058aa6",
                Value = actionItemClosed,
                Title = closedTitle
            });

            result = result.Where(d => d.Value > 0).ToList();

            return result;
        }
    }
}
