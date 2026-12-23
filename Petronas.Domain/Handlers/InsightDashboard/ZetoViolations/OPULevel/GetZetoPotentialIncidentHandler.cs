//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetZetoPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetZetoPotentialIncidentCommand, ZetoPotentialIncidentViewModel>
//    {
//        public GetZetoPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<ZetoPotentialIncidentViewModel> ExecuteAsync(GetZetoPotentialIncidentCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            // Optimize Zeto query: should get from Analytic table
//            var query = unitOfWork.UAUCAnalyticRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    Status = d.Report.Status,
//                    ObservationDateTime = d.Report.ObservationDateTime,
//                    PotentialZetoId = d.PotentialZetoId,
//                    ZetoDescription = d.PotentialZeto.ZetoDescription,
//                    IsActiveMisc = d.PotentialZeto.IsActiveMisc,

//                    IllnessInjury = d.IllnessInjury,
//                    FireExplosion = d.FireExplosion,
//                    Lopc = d.Lopc,

//                    IsHideForUAUC = d.Report.Location.IsHideForUAUC,
//                    LocationId = d.Report.LocationId,
//                    OpuId = d.Report.MDEnterpriseId,
//                    BuId = d.Report.BuId,
//                });

//            if (request.IsMisc)
//                query = query.Where(d => d.IsActiveMisc);
//            query = query.Where(d => d.PotentialZetoId != null);
//            query = query.Where(d => d.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto);
//            if (request.PotentialZetoId != null)
//                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);
//            query = this.ApplyFilter(query, request);
//            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);

//            var grpDataItem = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
//                .Select(grp => new UAUCInsightIncidentGroupDto()
//                {
//                    IllnessInjury = grp.Key.IllnessInjury,
//                    FireExplosion = grp.Key.FireExplosion,
//                    Lopc = grp.Key.Lopc,
//                    Count = grp.Count()
//                })
//                .ToList();

//            var result = new ZetoPotentialIncidentViewModel();

//            result.Items.Add(new ColumnViewModel()
//            {
//                Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
//                Value = grpDataItem.Where(d => d.IllnessInjury == true).Sum(d => d.Count)
//            });
//            result.Items.Add(new ColumnViewModel()
//            {
//                Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
//                Value = grpDataItem.Where(d => d.FireExplosion == true).Sum(d => d.Count)
//            });
//            result.Items.Add(new ColumnViewModel()
//            {
//                Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
//                Value = grpDataItem.Where(d => d.Lopc == true).Sum(d => d.Count)
//            });
//            result.Items = result.Items.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ToList();

//            return result;
//        }
//    }
//}
