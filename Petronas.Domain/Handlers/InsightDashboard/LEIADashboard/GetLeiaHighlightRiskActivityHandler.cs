using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetLeiaHighlightRiskActivityHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaHighlightRiskActivityCommand, LeiaHighlightRiskActivityViewModel>
    {
        public GetLeiaHighlightRiskActivityHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaHighlightRiskActivityViewModel> ExecuteAsync(GetLeiaHighlightRiskActivityCommand request)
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

            var grpQuery = query.Where(x => x.ParentChecklistName != null)
                            .GroupBy(d => new { d.ActivityName, d.ParentChecklistName, d.ActivityPerformedBy })
                            .Select(grp => new
                            {
                                ActivityName = grp.Key.ActivityName,
                                ParentChecklistName = grp.Key.ParentChecklistName,
                                ActivityPerformedBy = grp.Key.ActivityPerformedBy.Replace(";", ", "),
                                DataDetail = grp.Select(x => new
                                {
                                    x.ObservationDateTime,
                                })
                            })
                           .OrderBy(x => x.ActivityName)
                           .ToList();

            var results = grpQuery.Select(x =>
            {
                var data = new LeiaHighlightRiskActivityViewModel
                {
                    Name = x.ActivityName,
                    ActivityPerformedBy = x.ActivityPerformedBy,
                    ParentChecklistNames = x.ParentChecklistName,
                };

                var totalCurrentTwoWeeks = x.DataDetail
                                                .Count(s => s.ObservationDateTime >= currentTwoWeeks && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1));
                var totalPreviousTwoWeeks = x.DataDetail
                                                .Count(s => s.ObservationDateTime >= previousTwoWeeks && s.ObservationDateTime < currentTwoWeeks);

                Nullable<decimal> value = null;

                if (totalPreviousTwoWeeks > 0)
                {
                    value = totalPreviousTwoWeeks != 0 ? Math.Round((decimal)(totalCurrentTwoWeeks - totalPreviousTwoWeeks) / totalPreviousTwoWeeks * 100, 0) : 0;

                    if (value < 0)
                    {
                        value *= -1;
                        data.Type = Constant.LeiaDashboard.Decrease;
                    }
                    else
                    {
                        data.Type = Constant.LeiaDashboard.Increase;
                    }
                }

                data.Value = value.HasValue ? value.Value : value;

                return data;
            })
            .OrderByDescending(x => x.Type)
            .ThenByDescending(x => x.Value)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Category)
            .ToList();

            return results.FirstOrDefault();
        }
    }
}
