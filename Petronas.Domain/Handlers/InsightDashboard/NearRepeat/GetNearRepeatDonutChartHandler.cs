//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetNearRepeatDonutChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDonutChartCommand, NearRepeatDonutChartViewModel>
//    {
//        public GetNearRepeatDonutChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<NearRepeatDonutChartViewModel> ExecuteAsync(GetNearRepeatDonutChartCommand request)
//        {
//            await UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    Status = d.Status,
//                    ObservationDateTime = d.ObservationDateTime,
//                    IllnessInjury = d.Analytic.IllnessInjury,
//                    FireExplosion = d.Analytic.FireExplosion,
//                    Lopc = d.Analytic.Lopc,
//                    Rid = d.Analytic.Rid,
//                    Duplicate = d.Analytic.Duplicate,

//                    IsHideForUAUC = d.Location.IsHideForUAUC,
//                    LocationId = d.LocationId,
//                    OpuId = d.MDEnterpriseId,
//                    BuId = d.BuId,
//                });

//            query = query.Where(d => d.Rid > 0);
//            switch (request.TabName)
//            {
//                case Constant.UAUCInsight.TabName.CORPORATION:
//                case Constant.UAUCInsight.TabName.BU:
//                    query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
//                    break;
//                case Constant.UAUCInsight.TabName.OPU:
//                    break;
//                default:
//                    break;
//            }
//            query = this.ApplyFilter(query, request, false);

//            query = query.Where(d => d.IllnessInjury != null || d.FireExplosion != null || d.Lopc != null);
//            var groupDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
//                .Select(grp => new
//                {
//                    grp.Key.IllnessInjury,
//                    grp.Key.FireExplosion,
//                    grp.Key.Lopc,
//                    Total = grp.Count()
//                })
//                .ToList();

//            var result = new NearRepeatDonutChartViewModel()
//            {
//                Total = groupDataItems.Sum(d => d.Total)
//            };
//            result.Items = new List<BaseChartViewModel>()
//            {
//                new BaseChartViewModel()
//                {
//                    Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
//                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury,
//                    Value = groupDataItems.Where(d => d.IllnessInjury == true).Sum(d => d.Total)
//                },
//                new BaseChartViewModel()
//                {
//                    Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
//                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion,
//                    Value = groupDataItems.Where(d => d.FireExplosion == true).Sum(d => d.Total)
//                },
//                new BaseChartViewModel()
//                {
//                    Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
//                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment,
//                    Value = groupDataItems.Where(d => d.Lopc == true).Sum(d => d.Total)
//                },
//            };
//            result.Items = result.Items.Where(d => d.Value > 0).ToList();

//            #region Fake Data
//            //var result = new NearRepeatDonutChartViewModel()
//            //{
//            //    NearRepeatDonutChart = new List<BaseChartViewModel>
//            //    {
//            //        new BaseChartViewModel
//            //        {
//            //            Name="Illness/Injury",
//            //            Value = 16,
//            //            Color = "#cfcade"
//            //        },
//            //        new BaseChartViewModel
//            //        {
//            //            Name="Fire/Explosion",
//            //            Value = 20,
//            //            Color = "#134a9a"
//            //        },
//            //        new BaseChartViewModel
//            //        {
//            //            Name= "LOPC",
//            //            Value = 60,
//            //            Color = "#0499b8"
//            //        }
//            //    }
//            //}; 
//            #endregion

//            return result;
//        }
//    }
//}
