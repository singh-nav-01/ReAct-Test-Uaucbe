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
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers
{
    public class GetLeiaPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaPotentialIncidentCommand, LeiaPotentialIncidentViewModel>
    {
        public GetLeiaPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaPotentialIncidentViewModel> ExecuteAsync(GetLeiaPotentialIncidentCommand request)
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
                var fromDate = request.StartDate.Value.Date;
                query = query.Where(d => d.ObservationDateTime >= fromDate);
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
                query = query.Where(d => d.LocationId == request.LocationId);
            }
            #endregion

            var grpQuery = query.GroupBy(d => d.IncidentCategory)
            .Select(grp => new
            {
                IncidentCategory = grp.Key,
                DataDetail = grp.Select(x => new
                {
                    x.ObservationDateTime,
                })
            })
            .ToList();

            var results = grpQuery.Select(x =>
            {
                var data = new LeiaPotentialIncidentViewModel
                {
                    Name = x.IncidentCategory,
                };

                var totalCurrentTwoWeeks = x.DataDetail
                                                .Where(s => s.ObservationDateTime >= currentTwoWeeks && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1))
                                                .Count();
                var totalPreviousTwoWeeks = x.DataDetail
                                                .Where(s => s.ObservationDateTime >= previousTwoWeeks && s.ObservationDateTime < currentTwoWeeks)
                                                .Count();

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
