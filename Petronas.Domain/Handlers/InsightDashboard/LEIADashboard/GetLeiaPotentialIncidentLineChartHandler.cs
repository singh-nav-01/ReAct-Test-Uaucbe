using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers
{
    public class GetLeiaPotentialIncidentLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaPotentialIncidentLineChartCommand, LeiaPotentialIncidentLineChartViewModel>
    {
        public GetLeiaPotentialIncidentLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaPotentialIncidentLineChartViewModel> ExecuteAsync(GetLeiaPotentialIncidentLineChartCommand request)
        {
            var currentDate = request.EndDate ?? DateTime.Now;// new DateTime(2021, 12, 05) - data test ;

            var currentTwoWeeks = currentDate.Date.AddDays(1).AddDays(-14);
            var previousTwoWeeks = currentTwoWeeks.AddDays(-14);

            request.StartDate = previousTwoWeeks;
            request.EndDate = currentDate;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCAnalyticPotentialIncidentRepository.GetQuery()
                .Select(d => new UAUCInsightSearchDto
                {
                    ObservationDateTime = d.ObservationDateTime,
                    PotentialIncidentId = d.PotentialZetoId,
                    PotentialIncidentDescription = d.PotentialZeto.ZetoDescription,

                    Status = d.Status,
                    LocationId = d.LocationId,
                    BuId = d.BuId,
                    OpuId = d.OpuId,

                    ParentChecklistNames = d.ParentChecklistNames,
                    IncidentCategory = d.IncidentCategory,
                    IsNearMiss = d.IsNearMiss,
                });

            #region Filter
            query = query.Where(x => x.IsNearMiss == false);

            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);

            if (request.StartDate != null)
            {
                var fromDateFilter = request.StartDate.Value.Date;
                query = query.Where(d => d.ObservationDateTime >= fromDateFilter);
            }
            if (request.EndDate != null)
            {
                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(d => d.ObservationDateTime <= toDate);
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId);
            }

            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }
            #endregion

            if (!string.IsNullOrEmpty(request.PotentialIncidentName))
            {
                query = query.Where(x => x.IncidentCategory == request.PotentialIncidentName);
            }

            if (!string.IsNullOrEmpty(request.ParentChecklistNames))
            {
                query = query.Where(x => x.ParentChecklistNames == request.ParentChecklistNames);
            }

            var grpQuery = query
            .Select(grp => new
            {
                IncidentCategory = grp.IncidentCategory,
                ParentChecklistName = grp.ParentChecklistNames,
                ObservationDateTime = grp.ObservationDateTime,
            })
            .ToList();

            var totalCurrentTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= currentTwoWeeks
                                                           && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1));

            var totalPreviousTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= previousTwoWeeks
                                                            && s.ObservationDateTime < currentTwoWeeks);

            var results = new LeiaPotentialIncidentLineChartViewModel();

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
