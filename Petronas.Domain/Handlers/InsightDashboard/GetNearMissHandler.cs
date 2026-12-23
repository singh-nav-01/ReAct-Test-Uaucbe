using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetNearMissHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearMissCommand, NearMissViewModel>
    {
        public GetNearMissHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<NearMissViewModel> ExecuteAsync(GetNearMissCommand request)
        {
            await UpdateHierachyToRequestAsync(request);
            request.ShowFirstDayOfMonth = true;

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    Status = d.Status,
                    IsNearMissAnalytic = d.Analytic.IsNearMiss,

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
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(d => d.IsNearMissAnalytic == true);
            query = query.Where(d => d.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
                    .Select(grp => new UAUCInsightDateGroupDto()
                    {
                        Date = grp.Key,
                        Count = grp.Count()
                    })
                    .ToList();

            var totalSpanDays = (request.EndDate - request.StartDate).Value.TotalDays;
            var result = new NearMissViewModel()
            {
                Total = grpDateItems.Sum(d => d.Count),
                AverageValue = Math.Round(grpDateItems.Sum(d => d.Count) / totalSpanDays, 0),
            };

            // Only show 7 nodes - 7 days with endDate filter
            var fromDate = request.StartDate.Value;
            if (request.EndDate != null && request.StartDate != null
                && (request.EndDate - request.StartDate).Value.Days > 6)
            {
                fromDate = request.EndDate.Value.Date.AddDays(-6);
            }

            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
            {
                var item = new TotalUAUCModel()
                {
                    Date = dt,
                    IsShow = true,
                    Value = grpDateItems.Where(d => d.Date == dt).Sum(d => d.Count)
                };
                result.Items.Add(item);
            }

            return result;
        }
    }
}