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
    public class GetHazardLineChartV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardLineChartCommand, HazardLineChartViewModel>
    {
        public GetHazardLineChartV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardLineChartViewModel> ExecuteAsync(GetHazardLineChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardRepository.GetQuery()
                 .Select(d => new UAUCInsightV2Dto()
                 {
                     ObservationDateTime = d.ObservationDateTime,
                     IsStaff = d.IsStaff,
                     ParentChecklistName = d.ParentChecklistName,
                     HazardClassification = d.HazardClassification,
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
                     AiscObservationSource = d.AiscObservationSource,
                 });

            query = this.ApplyFilterV2(query, request);
            if (!string.IsNullOrEmpty(request.HazardClassification))
                query = query.Where(x => x.HazardClassification == request.HazardClassification);

            //if (request.ParentChecklistId != null)
            //    query = query.Where(x => x.ParentChecklistId == request.ParentChecklistId);
            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ParentChecklistName.Equals(request.ParentChecklistName));

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
             .Select(grp => new UAUCInsightDateTypeGroupDto()
             {
                 Date = grp.Key,
                 Count = grp.Sum(d => d.ReportCount)
             })
             .ToList();

            var result = new HazardLineChartViewModel()
            {
                Total = grpDateItems.Sum(d => d.Count)
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
            }

            var item = new LineChartForOpuModel
            {
                Color = request.IsMisc ? Constant.DefaultMiscColor : Constant.DefaultColor,
                Name = request.ParentChecklistName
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

            //var result = new HazardLineChartForOpuViewModel
            //{
            //    Label = "",
            //    Total = 228,
            //    Item = new List<LineChartForOpuModel>
            //    {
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
