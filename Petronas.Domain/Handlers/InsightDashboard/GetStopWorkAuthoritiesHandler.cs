using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetStopWorkAuthoritiesHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkAuthoritiesCommand, StopWorkAuthoritiesViewModel>
    {
        public GetStopWorkAuthoritiesHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkAuthoritiesViewModel> ExecuteAsync(GetStopWorkAuthoritiesCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    StopWork = d.StopWork,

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

            query = query.Where(x => x.IsNearMiss == false);

            query = query.Where(d => d.StopWork == true);
            query = this.ApplyFilter(query, request);

            var result = new StopWorkAuthoritiesViewModel();

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
                .Select(grp => new UAUCInsightDateGroupDto()
                {
                    Date = grp.Key,
                    Count = grp.Count()
                })
                .ToList();
            result.Total = grpDateItems.Sum(d => d.Count);

            // Only show 7 nodes - 7 days with endDate filter
            var fromDate = request.StartDate.Value;
            if (request.EndDate != null && request.StartDate != null
                && (request.EndDate - request.StartDate).Value.Days > 6)
            {
                fromDate = request.EndDate.Value.Date.AddDays(-6);
            }
            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
            {
                var countItems = grpDateItems.Where(d => d.Date == dt).Sum(d => d.Count);

                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
                result.Datasets.Add(countItems);
            }

            #region Old Code - Binding all node by range
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    result.Labels.Add(date.ToString(Constant.UAUCInsight.DateMonthFormat));
            //    result.Datasets.Add(countItems);
            //    return "";
            //}); 
            #endregion

            #region Fake Data
            //var result = new StopWorkAuthoritiesViewModel()
            //{
            //    Labels = new string[] {
            //        "1MAY",
            //        "2MAY",
            //        "3MAY",
            //        "4MAY",
            //        "5MAY",
            //        "6MAY",
            //        "7MAY"
            //    },
            //    Datasets = new int[] { 45, 35, 78, 45, 56, 78, 89 }
            //};
            #endregion

            return result;
        }
    }
}