using Petronas.Core.Command;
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
    public class GetTopActivitiesPieChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetTopActivitiesPieChartCommand, TopActivitiesPieChartViewModel>
    {
        public GetTopActivitiesPieChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<TopActivitiesPieChartViewModel> ExecuteAsync(GetTopActivitiesPieChartCommand request)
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
            query = query.Where(d => !string.IsNullOrEmpty(d.ActivityNames));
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

            var result = new TopActivitiesPieChartViewModel()
            {
                Total = groupItems.Sum(d => d.Count),
                Items = new List<TopActivitiesPieChartItem>()
                {
                     new TopActivitiesPieChartItem
                     {
                         IllnessInjury = true,
                         Value = groupItems.Where(d => d.IllnessInjury == true).Sum(d=>d.Count)
                     },
                     new TopActivitiesPieChartItem
                     {
                         FireExplosion = true,
                         Value = groupItems.Where(d => d.FireExplosion == true).Sum(d=>d.Count)
                     },
                     new TopActivitiesPieChartItem
                     {
                         Lopc = true,
                         Value = groupItems.Where(d => d.Lopc == true).Sum(d=>d.Count)
                     },
                }
            };
            result.Items = result.Items.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ToList();

            #region Fake Data
            //var items = new List<GetTopActivitiesPieChartItem>
            //{
            //    new GetTopActivitiesPieChartItem
            //    {
            //        Name = "Illness/Injury",
            //        Value = 145,
            //        Color = "#1C2C73"
            //    },
            //    new GetTopActivitiesPieChartItem
            //    {
            //        Name = "Fire/Explosion",
            //        Value = 39,
            //        Color = "#04A09C"
            //    },
            //    new GetTopActivitiesPieChartItem
            //    {
            //        Name = "LOPC",
            //        Value = 19,
            //        Color = "#CFCADE"
            //    }
            //};

            //var result = new GetTopActivitiesPieChartViewModel
            //{
            //    Items = items
            //};
            #endregion

            return result;
        }
    }
}