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
    public class GetNearRepeatLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatLineChartCommand, NearRepeatLineChartViewModel>
    {
        public GetNearRepeatLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatLineChartViewModel> ExecuteAsync(GetNearRepeatLineChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Observation = d.Observation,
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    Rid = d.Analytic.Rid,
                    //Duplicate = d.Analytic.Duplicate,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.Rid > 0);
            //query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
            query = this.ApplyFilter(query, request, false);
            if (!string.IsNullOrEmpty(request.Observation))
                query = query.Where(x => x.Observation == request.Observation);

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
             .Select(grp => new UAUCInsightDateTypeGroupDto()
             {
                 Date = grp.Key,
                 Count = grp.Count()
             })
             .ToList();

            var result = new NearRepeatLineChartViewModel()
            {
                Total = grpDateItems.Sum(d => d.Count)
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
            }

            var item = new LineChartForOpuModel
            {
                Color = request.IsMisc ? Constant.DefaultMiscColor : Constant.DefaultColor
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                var chartItem = new LineChartForOpuItem()
                {
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Value = grpDateItems.Where(d => d.Date.Value.Date == dt).Sum(d => d.Count),
                };

                item.Datas.Add(chartItem);
            }

            result.Items.Add(item);

            #region Fake Data

            //var random = new Random();

            //var min = 30;
            //var max = 250;

            //var result = new NearRepeatLineChartForOpuViewModel
            //{
            //    Total = 228,
            //    Item = new List<LineChartForOpuModel>
            //    {
            //        new LineChartForOpuModel
            //        {
            //            Color = "blue",
            //            Name = "",
            //            Datas = new List<LineChartForOpuItem>
            //            {
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "LOPC", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "LOPC", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "LOPC", Date = DateTime.Now.ToString("d MMM dddd") },
            //            }
            //        },

            //        new LineChartForOpuModel
            //        {
            //            Color = "red",
            //            Name = "",
            //            Datas = new List<LineChartForOpuItem>
            //            {
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMA", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMA", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMA", Date = DateTime.Now.ToString("d MMM dddd") },
            //            }
            //        },

            //        new LineChartForOpuModel
            //        {
            //            Color = "yellow",
            //            Name = "",
            //            Datas = new List<LineChartForOpuItem>
            //            {
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
            //            }
            //        }
            //    }
            //};

            #endregion

            return result;
        }
    }
}
