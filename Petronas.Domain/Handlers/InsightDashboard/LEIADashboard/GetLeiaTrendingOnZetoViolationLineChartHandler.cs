using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetLeiaTrendingOnZetoViolationLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaTrendingOnZetoViolationLineChartCommand, LeiaTrendingOnZetoViolationLineChartViewModel>
    {
        public GetLeiaTrendingOnZetoViolationLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
              base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaTrendingOnZetoViolationLineChartViewModel> ExecuteAsync(GetLeiaTrendingOnZetoViolationLineChartCommand request)
        {
            var currentDate = request.EndDate ?? DateTime.Now;// new DateTime(2021, 12, 05) - data test ;
            var previous28Day = currentDate.AddDays(-28);

            var currentTwoWeeks = currentDate.Date.AddDays(1).AddDays(-14);
            var previousTwoWeeks = currentTwoWeeks.AddDays(-14);

            request.StartDate = previousTwoWeeks;
            request.EndDate = currentDate;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
            .Where(d => d.Analytic != null && d.Analytic.PotentialZeto != null
                        && d.Analytic.PotentialZeto.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto)
            .Select(d => new UAUCInsightSearchDto()
            {
                ObservationDateTime = d.ObservationDateTime,
                PotentialZetoId = d.Analytic.PotentialZetoId,
                ZetoDescription = d.Analytic.PotentialZeto.ZetoDescription,
                IsActiveMisc = d.Analytic.PotentialZeto.IsActiveMisc,

                Status = d.Status,
                IsHideForUAUC = d.Location.IsHideForUAUC,
                IsWFH = d.IsWFH,
                IsStaff = d.IsStaff,
                LocationId = d.LocationId,
                OpuId = d.MDEnterpriseId,
                BuId = d.BuId,
                LocationPdtId = d.LocationPdtId,
                OpuPdtId = d.MDEnterprisePdtId,
                BuPdtId = d.BuPdtId,

                CompanyOid = d.CompanyOid,
                SponsoringDepartmentId = d.SponsoringDepartmentId,
                SubDepartmentId = d.SubDepartmentId,
                ParentChecklistNames = d.ParentChecklistNames,
                IsNearMiss = d.IsNearMiss,
            });


            query = query.Where(d => d.IsNearMiss == false);

            if (!string.IsNullOrEmpty(request.ZetoName))
            {
                query = query.Where(x => x.ZetoDescription == request.ZetoName);
            }

            if (!string.IsNullOrEmpty(request.ParentChecklistNames))
            {
                query = query.Where(x => x.ParentChecklistNames == request.ParentChecklistNames);
            }

            query = this.ApplySearchFilter(query, request);

            var grpQuery = query.Where(x => x.ParentChecklistNames != null)
                                  .Select(grp => new
                                  {
                                      ZetoDescription = grp.ZetoDescription,
                                      ParentChecklistNames = grp.ParentChecklistNames,
                                      ObservationDateTime = grp.ObservationDateTime,
                                  })
                                  .ToList();

            var totalCurrentTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= currentTwoWeeks
                                                          && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1));

            var totalPreviousTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= previousTwoWeeks
                                                            && s.ObservationDateTime < currentTwoWeeks);

            var results = new LeiaTrendingOnZetoViolationLineChartViewModel();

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
