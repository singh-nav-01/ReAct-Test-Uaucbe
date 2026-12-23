using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetLeiaHighlightRiskActivityLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaHighlightRiskActivityLineChartCommand, LeiaHighlightRiskActivityLineChartViewModel>
    {
        public GetLeiaHighlightRiskActivityLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
              base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaHighlightRiskActivityLineChartViewModel> ExecuteAsync(GetLeiaHighlightRiskActivityLineChartCommand request)
        {
            var currentDate = request.EndDate ?? DateTime.Now;// new DateTime(2021, 12, 05) - data test ;

            var currentTwoWeeks = currentDate.Date.AddDays(1).AddDays(-14);
            var previousTwoWeeks = currentTwoWeeks.AddDays(-14);

            request.StartDate = previousTwoWeeks;
            request.EndDate = currentDate;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportActivityRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    ReportId = d.UAUCReportId,
                    Status = d.UAUCReport.Status,
                    ObservationDateTime = d.UAUCReport.ObservationDateTime,

                    ActivityName = d.Activity.Name,

                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
                    IsWFH = d.UAUCReport.IsWFH,
                    IsStaff = d.UAUCReport.IsStaff,
                    LocationId = d.UAUCReport.LocationId,
                    OpuId = d.UAUCReport.MDEnterpriseId,
                    BuId = d.UAUCReport.BuId,
                    LocationPdtId = d.UAUCReport.LocationPdtId,
                    OpuPdtId = d.UAUCReport.MDEnterprisePdtId,
                    BuPdtId = d.UAUCReport.BuPdtId,

                    CompanyOid = d.UAUCReport.CompanyOid,
                    SponsoringDepartmentId = d.UAUCReport.SponsoringDepartmentId,
                    SubDepartmentId = d.UAUCReport.SubDepartmentId,
                    AiscObservationSource = d.UAUCReport.AiscObservationSource,
                    ParentChecklistName = d.UAUCReport.ParentChecklistNames,
                    ActivityPerformedBy = d.UAUCReport.ActivityPerformedBy,
                });

            query = query.Where(d => !string.IsNullOrEmpty(d.ActivityName));

            query = this.ApplyFilter(query, request);

            if (!string.IsNullOrEmpty(request.ActivityName))
            {
                query = query.Where(x => x.ActivityName == request.ActivityName);
            }

            if (!string.IsNullOrEmpty(request.ParentChecklistNames))
            {
                query = query.Where(x => x.ParentChecklistName == request.ParentChecklistNames);
            }

            if (!string.IsNullOrEmpty(request.ActivityPerformedBy))
            {
                var check = Regex.IsMatch(request.ActivityPerformedBy, @"\,");
                var searcActivityPerformedBy = string.Empty;

                if (check)
                    searcActivityPerformedBy = request.ActivityPerformedBy.Replace(", ", ";");
                else
                    searcActivityPerformedBy = request.ActivityPerformedBy;

                query = query.Where(x => x.ActivityPerformedBy == searcActivityPerformedBy);
            }

            var grpQuery = query.Where(x => x.ParentChecklistName != null)
                            .Select(grp => new
                            {
                                ActivityName = grp.ActivityName,
                                ParentChecklistName = grp.ParentChecklistName,
                                ActivityPerformedBy = grp.ActivityPerformedBy.Replace(";", ", "),
                                ObservationDateTime = grp.ObservationDateTime,
                            })
                           .ToList();

            var totalCurrentTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= currentTwoWeeks
                                                            && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1));

            var totalPreviousTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= previousTwoWeeks
                                                            && s.ObservationDateTime < currentTwoWeeks);

            var results = new LeiaHighlightRiskActivityLineChartViewModel();

            results.Items = new List<HighlightRiskActivityLineChartModel>()
            {
                new HighlightRiskActivityLineChartModel()
                {
                    Name = "Current 2 Weeks ("
                            + currentTwoWeeks.ToString("dd/MM/yyyy") + " - "
                            + currentDate.Date.AddDays(1).AddSeconds(-1).ToString("dd/MM/yyyy")
                            + ")",
                    Value = totalCurrentTwoWeeks,
                },
                new HighlightRiskActivityLineChartModel()
                {
                    Name = "Previous 2 Weeks ("
                            + previousTwoWeeks.ToString("dd/MM/yyyy") + " - "
                            + currentTwoWeeks.AddDays(-1).ToString("dd/MM/yyyy")
                            + ")",
                    Value = totalPreviousTwoWeeks,
                },
            };

            return results;
        }
    }
}
