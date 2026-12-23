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
    public class GetPotentialIncidentByLevelDonutChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentByLevelDonutChartCommand, PotentialIncidentByLevelDonutChartViewModel>
    {
        public GetPotentialIncidentByLevelDonutChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialIncidentByLevelDonutChartViewModel> ExecuteAsync(GetPotentialIncidentByLevelDonutChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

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
            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);
            query = ApplyFilter(query, request);

            var grpDataItems = query.GroupBy(x => new { x.IllnessInjury, x.FireExplosion, x.Lopc })
                .Select(grp => new
                {
                    grp.Key.IllnessInjury,
                    grp.Key.FireExplosion,
                    grp.Key.Lopc,
                    Total = grp.Count()
                })
                .ToList();

            var result = new PotentialIncidentByLevelDonutChartViewModel
            {
                Total = grpDataItems.Sum(d => d.Total)
            };

            result.Items = new List<PotentialIncidentByLevelDonutChartModel>
            {
                 new PotentialIncidentByLevelDonutChartModel
                 {
                     Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                     Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury,
                     Value = grpDataItems.Where(x => x.IllnessInjury == true).Sum(s => s.Total)
                 },
                 new PotentialIncidentByLevelDonutChartModel
                 {
                     Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                     Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion,
                     Value = grpDataItems.Where(x => x.FireExplosion == true).Sum(s => s.Total)
                 },
                 new PotentialIncidentByLevelDonutChartModel
                 {
                     Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                     Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment,
                     Value = grpDataItems.Where(x => x.Lopc == true).Sum(s => s.Total)
                 }
            };

            result.Items = result.Items.Where(x => x.Value > 0).ToList();

            #region Fake Data

            //var result = new PotentialIncidentByLevelDonutChartViewModel()
            //{
            //    Total = 45,
            //    Items = new List<PotentialIncidentByLevelDonutChartModel>()
            //    {
            //        new PotentialIncidentByLevelDonutChartModel() { Name = "Unsafe Act", Value = 68, Color = "#58478d" },
            //        new PotentialIncidentByLevelDonutChartModel() { Name = "Unsafe Condition", Value = 42, Color = "#ffbe4f" },
            //        new PotentialIncidentByLevelDonutChartModel() { Name = "Safe Act", Value = 18, Color = "#9ad8d2" },
            //    }
            //};

            #endregion

            return result;
        }
    }
}
