using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard
{
    public class GetUAUCSOColumnChartbyCheckListHandler : BaseStatisticDashboardHandler, ICommandHandler<GetUAUCSOColumnChartbyCheckListCommand, UAUCSOColumnChartbyCheckListViewModel>
    {
        public GetUAUCSOColumnChartbyCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCSOColumnChartbyCheckListViewModel> ExecuteAsync(GetUAUCSOColumnChartbyCheckListCommand request)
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
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            if (request.Hazard == Constant.UAUC.EnumerationItemName.HazardClassification.SafeObservation)
            {
                request.Hazard = Constant.UAUC.EnumerationItemName.HazardClassification.SafeAct;
            }

            if (request.Hazard == "Remote Work (Work From Home) Report")
            {
                request.Hazard = Constant.UAUC.EnumerationItemName.HazardClassification.WorkFromHome;
            }

            var reportChecklistQuery = unitOfWork.UAUCReportChecklistRepository.GetQuery();
            var checkListQuery = unitOfWork.MDCheckListRepository.GetQuery(true).Where(c => c.Type == request.Hazard);
            var reportChecklistTypeQuery = from rc in reportChecklistQuery
                                           join q in query on rc.UAUCReportId equals q.ReportId
                                           join c in checkListQuery on rc.ChecklistId equals c.Id
                                           select new
                                           {
                                               ChecklistId = rc.ChecklistId,
                                               ChecklistName = c.Name,
                                               ParentChecklistId = rc.ParentChecklistId ?? rc.ChecklistId,
                                               ParentChecklistName = rc.ParentChecklist.Name.Trim() ?? c.Name,
                                               ReportId = rc.UAUCReportId,
                                           };

            var reportChecklistType = reportChecklistTypeQuery.ToList();

            var parentChecklists = reportChecklistType.Select(c => c.ParentChecklistName).Distinct().ToList();

            var colorHelper = new ColorHelper();
            var result = new UAUCSOColumnChartbyCheckListViewModel();
            var reportByChecklistPointModels = new UAUCSOColumnChartbyCheckListModel();
            foreach (var parentChecklist in parentChecklists)
            {
                var childChecklists = reportChecklistType.Where(c => c.ParentChecklistName == parentChecklist
                    && c.ParentChecklistId != c.ChecklistId)
                    .Select(c => c.ChecklistName)
                    .Distinct()
                    .ToList();
                var parentReportCount = reportChecklistType.Where(x => x.ParentChecklistName == parentChecklist)
                    .GroupBy(x => x.ReportId)
                    .Count();
                if (parentReportCount > 0)
                {
                    var parentNode = new UAUCSOColumnChartbyChecklistData()
                    {
                        Name = parentChecklist,
                        Type = request.Hazard,
                        Color = colorHelper.NextColor(),
                        Y = parentReportCount,
                    };
                    foreach (var childChecklist in childChecklists)
                    {
                        var reportCount = reportChecklistType.Count(t => t.ChecklistName == childChecklist && t.ParentChecklistName == parentChecklist);
                        if (reportCount > 0)
                        {
                            var reportName = childChecklist;
                            parentNode.SubData.Add(new UAUCSOColumnChartbySubChecklistData()
                            {
                                SubName = reportName,
                                SubY = reportCount
                            });
                        }
                    }

                    reportByChecklistPointModels.Data.Add(parentNode);
                }
            }

            if (reportByChecklistPointModels.Data.Any())
            {
                reportByChecklistPointModels.Data = reportByChecklistPointModels.Data.OrderByDescending(d => d.Y).ToList();
                result.Items.Add(reportByChecklistPointModels);
            }

            return result;
        }
    }
}
