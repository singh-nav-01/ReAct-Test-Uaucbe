using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetUAUCSOColumnChartByStatusHandler : BaseStatisticDashboardHandler, ICommandHandler<GetUAUCSOColumnChartByStatusCommand, UAUCSOColumnChartByStatusViewModel>
    {
        public GetUAUCSOColumnChartByStatusHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {

        }

        public async Task<UAUCSOColumnChartByStatusViewModel> ExecuteAsync(GetUAUCSOColumnChartByStatusCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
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

            query = this.ApplyFilter(query, request);

            var result = new UAUCSOColumnChartByStatusViewModel();
            var unsafeActChartModel = new UAUCSOColumnChartByStatusModel()
            {
                Name = Constant.UAUC.HazardClassification.UnsafeAct,
                Color = Constant.UAUCStatisticDashboard.HazardClassificationColor.UnsafeAct
            };
            var unsafeConditionChartModel = new UAUCSOColumnChartByStatusModel()
            {
                Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                Color = Constant.UAUCStatisticDashboard.HazardClassificationColor.UnsafeCondition
            };
            var safeActChartModel = new UAUCSOColumnChartByStatusModel()
            {
                Name = Constant.UAUC.HazardClassification.SafeAct,
                Color = Constant.UAUCStatisticDashboard.HazardClassificationColor.SafeAct
            };

            result.Items.Add(unsafeActChartModel);
            result.Items.Add(unsafeConditionChartModel);
            result.Items.Add(safeActChartModel);

            var statusItemsFirst = new List<string>
            {
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
            };

            var statusItemsSecond = new List<string>
            {
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Rejected,
            };

            var reportStatusOpen = new List<string>
            {
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved
            };

            query = query.Where(d => d.Status != null);

            var grpDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, d.Status })
                .Select(grp => new
                {
                    grp.Key.IsUnsafeAct,
                    grp.Key.IsUnsafeCondition,
                    grp.Key.IsSafeAct,
                    grp.Key.Status,
                    Total = grp.Count()
                }).ToList();

            foreach (var statusItemF in statusItemsFirst)
            {
                result.Labels.Add(statusItemF);

                int countUnsafeActF = grpDataItems.Where(d => d.IsUnsafeAct && d.Status == statusItemF)
                                .Sum(d => d.Total);
                unsafeActChartModel.Data.Add(countUnsafeActF);

                int countUnsafeConditonF = grpDataItems.Where(d => d.IsUnsafeCondition && d.Status == statusItemF)
                    .Sum(d => d.Total);
                unsafeConditionChartModel.Data.Add(countUnsafeConditonF);

                int countSafeActF = grpDataItems.Where(d => d.IsSafeAct && d.Status == statusItemF)
                    .Sum(d => d.Total);
                safeActChartModel.Data.Add(countSafeActF);
            }

            result.Labels.Add(Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open);

            int countUnsafeActOpen = grpDataItems.Where(d => d.IsUnsafeAct && reportStatusOpen.Contains(d.Status))
                    .Sum(d => d.Total);
            unsafeActChartModel.Data.Add(countUnsafeActOpen);

            int countUnsafeConditonOpen = grpDataItems.Where(d => d.IsUnsafeCondition && reportStatusOpen.Contains(d.Status))
                    .Sum(d => d.Total);
            unsafeConditionChartModel.Data.Add(countUnsafeConditonOpen);

            int countSafeActOpen = grpDataItems.Where(d => d.IsSafeAct && reportStatusOpen.Contains(d.Status))
                    .Sum(d => d.Total);
            safeActChartModel.Data.Add(countSafeActOpen);

            foreach (var statusItemS in statusItemsSecond)
            {
                result.Labels.Add(statusItemS);

                int countUnsafeActS = grpDataItems.Where(d => d.IsUnsafeAct && d.Status == statusItemS)
                                .Sum(d => d.Total);
                unsafeActChartModel.Data.Add(countUnsafeActS);

                int countUnsafeConditonS = grpDataItems.Where(d => d.IsUnsafeCondition && d.Status == statusItemS)
                    .Sum(d => d.Total);
                unsafeConditionChartModel.Data.Add(countUnsafeConditonS);

                int countSafeActS = grpDataItems.Where(d => d.IsSafeAct && d.Status == statusItemS)
                    .Sum(d => d.Total);
                safeActChartModel.Data.Add(countSafeActS);
            }

            return result;
        }
    }
}
