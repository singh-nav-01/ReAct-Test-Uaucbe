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
    public class GetZetoLineChartV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetZetoLineChartCommand, ZetoLineChartViewModel>
    {
        public GetZetoLineChartV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ZetoLineChartViewModel> ExecuteAsync(GetZetoLineChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            // Optimize Zeto query: should get from Analytic table
            var query = unitOfWork.SummaryZetoRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    PotentialZetoId = d.ZetoId,
                    ZetoDescription = d.Zeto.ZetoDescription,
                    IsActiveMisc = d.Zeto.IsActiveMisc,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);

            if (request.PotentialZetoId != null)
                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
             .Select(grp => new UAUCInsightDateTypeGroupDto()
             {
                 Date = grp.Key,
                 Count = grp.Sum(d => d.ReportCount)
             })
             .ToList();

            var result = new ZetoLineChartViewModel()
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

            //var result = new ZetoLineChartForOpuViewModel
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
