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
    public class GetTotalUAUCHandler : BaseInsightDashboardHandler, ICommandHandler<GetTotalUAUCCommand, TotalUAUCViewModel>
    {
        public GetTotalUAUCHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<TotalUAUCViewModel> ExecuteAsync(GetTotalUAUCCommand request)
        {
            await UpdateHierachyToRequestAsync(request);
            request.ShowFirstDayOfMonth = true;

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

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
            query = this.ApplyFilter(query, request);

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
                    .Select(grp => new UAUCInsightDateGroupDto()
                    {
                        Date = grp.Key,
                        Count = grp.Count()
                    })
                    .ToList();

            var totalSpanDays = (request.EndDate - request.StartDate).Value.TotalDays;
            var result = new TotalUAUCViewModel()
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

            //#region Old Code - Show total on date range filter
            //var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
            //        .Select(grp => new UAUCInsightDateGroupDto()
            //        {
            //            Date = grp.Key,
            //            Count = grp.Count()
            //        })
            //        .ToList();

            //var totalSpanDays = (request.EndDate - request.StartDate).Value.TotalDays;
            //var result = new TotalUAUCViewModel()
            //{
            //    Total = grpDateItems.Sum(d => d.Count),
            //    AverageValue = Math.Round(grpDateItems.Sum(d => d.Count) / totalSpanDays, 0),
            //};

            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    var item = new TotalUAUCModel()
            //    {
            //        Date = date,
            //        IsShow = isShow,
            //        Value = countItems
            //    };
            //    result.Items.Add(item);
            //    return "";
            //});
            //#endregion

            //#region Fake Data
            //var time = DateTime.Today;

            //var result = new TotalUAUCViewModel()
            //{
            //    Total = 493,
            //    Labels = new string[] {
            //        time.AddDays(-3).ToString("dd"),
            //        time.AddDays(-2).ToString("dd"),
            //        time.AddDays(-1).ToString("dd"),
            //        time.ToString("dd"),
            //        time.AddDays(1).ToString("dd"),
            //        time.AddDays(2).ToString("dd"),
            //        time.AddDays(3).ToString("dd"),
            //    },
            //    Datasets = new int[]
            //    {
            //        45, 35, 78, 45, 56, 78, 89
            //    }
            //};
            //#endregion

            return result;
        }
    }
}