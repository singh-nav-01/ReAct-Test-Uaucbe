using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTopActivitiesSubCategoryPieChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetTopActivitiesSubCategoryPieChartCommand, TopActivitiesSubCategoryPieChartViewModel>
    {
        public GetTopActivitiesSubCategoryPieChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<TopActivitiesSubCategoryPieChartViewModel> ExecuteAsync(GetTopActivitiesSubCategoryPieChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

                    ActivityNames = d.ActivityNames,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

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

            if (!string.IsNullOrEmpty(request.Activity))
                query = query.Where(d => d.ActivityNames.Contains(";" + request.Activity + ";"));

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                default:
                    break;
            }

            query = this.ApplyFilter(query, request);

            var groupItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new
                {
                    IllnessInjury = grp.Key.IllnessInjury,
                    FireExplosion = grp.Key.FireExplosion,
                    Lopc = grp.Key.Lopc,
                    Count = grp.Count()
                })
                .ToList();

            var result = new TopActivitiesSubCategoryPieChartViewModel();
            result.Total = groupItems.Sum(d => d.Count);
            result.Items = new List<TopActivitiesSubCategoryPieChartItem>()
            {
                new TopActivitiesSubCategoryPieChartItem
                {
                    IllnessInjury = true,
                    Value = groupItems.Where(d => d.IllnessInjury == true).Sum(d=>d.Count)
                },
                new TopActivitiesSubCategoryPieChartItem
                {
                    FireExplosion = true,
                    Value = groupItems.Where(d => d.FireExplosion == true).Sum(d=>d.Count)
                },
                new TopActivitiesSubCategoryPieChartItem
                {
                    Lopc = true,
                    Value = groupItems.Where(d => d.Lopc == true).Sum(d=>d.Count)
                },
            };
            result.Items = result.Items.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ToList();

            #region Fake Data
            //var items = new List<TopActivitiesSubCategoryPieChartItem>
            //{
            //    new TopActivitiesSubCategoryPieChartItem
            //    {
            //        Name = "Item 1",
            //        Value = 30,
            //        Color = "#4457AC"
            //    },
            //    new TopActivitiesSubCategoryPieChartItem
            //    {
            //        Name = "Item 2",
            //        Value = 30,
            //        Color = "#0EA9A9"
            //    },
            //    new TopActivitiesSubCategoryPieChartItem
            //    {
            //        Name = "Item 3",
            //        Value = 40,
            //        Color = "#FFBBB3"
            //    }
            //};

            //var result = new TopActivitiesSubCategoryPieChartViewModel
            //{
            //    Items = items
            //};
            #endregion

            return result;
        }
    }
}