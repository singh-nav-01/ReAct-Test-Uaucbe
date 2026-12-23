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
    public class GetNearRepeatDonutChartV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDonutChartCommand, NearRepeatDonutChartViewModel>
    {
        public GetNearRepeatDonutChartV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatDonutChartViewModel> ExecuteAsync(GetNearRepeatDonutChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryNearRepeatDetailsRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    IllnessInjury = d.IllnessInjury,
                    FireExplosion = d.FireExplosion,
                    Lopc = d.Lopc,
                    MutiParentChecklistIds = d.ParentChecklistIds,
                    MutiParentChecklistNames = d.ParentChecklistNames,
                    Duplicate = d.Duplicate,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request, false);
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat
                        || d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate); // remove request: NR tab is equal to both Duplicate = 1 and Duplicate = 0
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    break;
                default:
                    break;
            }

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

            query = query.Where(d => d.IllnessInjury != null || d.FireExplosion != null || d.Lopc != null);
            var groupDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new
                {
                    grp.Key.IllnessInjury,
                    grp.Key.FireExplosion,
                    grp.Key.Lopc,
                    Total = grp.Sum(d => d.ReportCount)
                })
                .ToList();

            var result = new NearRepeatDonutChartViewModel();
            result.Total = groupDataItems.Sum(d => d.Total);

            result.Items = new List<BaseChartViewModel>()
            {
                new BaseChartViewModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury,
                    Value = groupDataItems.Where(d => d.IllnessInjury == true).Sum(d => d.Total)
                },
                new BaseChartViewModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion,
                    Value = groupDataItems.Where(d => d.FireExplosion == true).Sum(d => d.Total)
                },
                new BaseChartViewModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment,
                    Value = groupDataItems.Where(d => d.Lopc == true).Sum(d => d.Total)
                },
            };
            result.Items = result.Items.Where(d => d.Value > 0).ToList();

            #region Fake Data
            //var result = new NearRepeatDonutChartViewModel()
            //{
            //    Items = new List<BaseChartViewModel>
            //    {
            //        new BaseChartViewModel
            //        {
            //            Name="Illness/Injury",
            //            Value = 12,
            //            Color = "#cfcade"
            //        },
            //        new BaseChartViewModel
            //        {
            //            Name="Fire/Explosion",
            //            Value = 60,
            //            Color = "#134a9a"
            //        },
            //        new BaseChartViewModel
            //        {
            //            Name= "LOPC",
            //            Value = 12,
            //            Color = "#0499b8"
            //        }
            //    },
            //    Total = 88
            //};

            //if (request.BuId != null)
            //{
            //    result = new NearRepeatDonutChartViewModel()
            //    {
            //        Items = new List<BaseChartViewModel>
            //    {
            //        new BaseChartViewModel
            //        {
            //            Name="Illness/Injury",
            //            Value = 7,
            //            Color = "#cfcade"
            //        },
            //        new BaseChartViewModel
            //        {
            //            Name="Fire/Explosion",
            //            Value = 10,
            //            Color = "#134a9a"
            //        },
            //        new BaseChartViewModel
            //        {
            //            Name= "LOPC",
            //            Value = 7,
            //            Color = "#0499b8"
            //        }
            //    },
            //        Total = 24
            //    };
            //}
            #endregion

            return result;
        }
    }
}
