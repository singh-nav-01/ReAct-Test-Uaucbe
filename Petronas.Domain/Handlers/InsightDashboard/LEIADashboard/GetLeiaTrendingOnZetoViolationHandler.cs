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
    public class GetLeiaTrendingOnZetoViolationHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaTrendingOnZetoViolationCommand, LeiaTrendingOnZetoViolationViewModel>
    {
        public GetLeiaTrendingOnZetoViolationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
              base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaTrendingOnZetoViolationViewModel> ExecuteAsync(GetLeiaTrendingOnZetoViolationCommand request)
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

            query = this.ApplySearchFilter(query, request);

            var grpQuery = query.Where(x => x.ParentChecklistNames != null)
                                .GroupBy(d => new { d.PotentialZetoId, d.ZetoDescription, d.ParentChecklistNames })
                                .Select(grp => new
                                {
                                    ZetoDescription = grp.Key.ZetoDescription,
                                    ParentChecklistNames = grp.Key.ParentChecklistNames,
                                    DataDetail = grp.Select(x => new
                                    {
                                        x.ObservationDateTime,
                                    })
                                })
                                .OrderBy(x => x.ZetoDescription)
                                .ToList();

            var results = grpQuery.Select(x =>
            {
                var data = new LeiaTrendingOnZetoViolationViewModel
                {
                    Name = x.ZetoDescription,
                    ParentChecklistNames = x.ParentChecklistNames,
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
