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
    public class GetLineChartSubCategorytV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardSubCategoryLineChartCommand, HazardSubCategoryLineChartViewModel>
    {
        public GetLineChartSubCategorytV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardSubCategoryLineChartViewModel> ExecuteAsync(GetHazardSubCategoryLineChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardExtensionRepository.GetQuery()
                 .Select(d => new UAUCInsightV2Dto()
                 {
                     ObservationDateTime = d.ObservationDateTime,
                     IsStaff = d.IsStaff,
                     ParentChecklistName = d.ParentChecklistName,
                     ChecklistName = d.ChecklistName,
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

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ParentChecklistName.Equals(request.ParentChecklistName));

            if (!string.IsNullOrEmpty(request.ChecklistName))
                query = query.Where(x => x.ChecklistName.Equals(request.ChecklistName));

            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
             .Select(grp => new UAUCInsightDateTypeGroupDto()
             {
                 Date = grp.Key,
                 Count = grp.Sum(d => d.ReportCount)
             })
             .ToList();

            var result = new HazardSubCategoryLineChartViewModel()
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
                Name = request.ChecklistName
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
