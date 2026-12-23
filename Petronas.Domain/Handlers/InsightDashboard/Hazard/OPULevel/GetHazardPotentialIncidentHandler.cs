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
//    public class GetHazardPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardPotentialIncidentCommand, GetHazardPotentialIncidentViewModel>
//    {
//        public GetHazardPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<GetHazardPotentialIncidentViewModel> ExecuteAsync(GetHazardPotentialIncidentCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                 .Select(d => new UAUCInsightDto()
//                 {
//                     ReportId = d.UAUCReportId,
//                     Status = d.UAUCReport.Status,
//                     ObservationDateTime = d.UAUCReport.ObservationDateTime,
//                     ParentChecklistId = d.ParentChecklistId,

//                     IllnessInjury = d.UAUCReport.Analytic.IllnessInjury,
//                     FireExplosion = d.UAUCReport.Analytic.FireExplosion,
//                     Lopc = d.UAUCReport.Analytic.Lopc,

//                     IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                     LocationId = d.UAUCReport.LocationId,
//                     OpuId = d.UAUCReport.MDEnterpriseId,
//                     BuId = d.UAUCReport.BuId,
//                 });

//            query = this.ApplyFilter(query, request);
//            if (request.ParentChecklistId != null)
//                query = query.Where(x => x.ParentChecklistId == request.ParentChecklistId);

//            var grpDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
//             .Select(grp => new
//             {
//                 IllnessInjury = grp.Key.IllnessInjury,
//                 FireExplosion = grp.Key.FireExplosion,
//                 Lopc = grp.Key.Lopc,
//                 Count = grp.Select(d => d.ReportId).Distinct().Count()
//             })
//             .ToList();

//            var result = new GetHazardPotentialIncidentViewModel
//            {
//                Type = "Potential Incident",
//                Items = new List<ColumnViewModel>
//                {
//                    new ColumnViewModel
//                    {
//                        Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
//                        Value = grpDataItems.Where(x => x.FireExplosion == true).Sum(d => d.Count)
//                    },
//                    new ColumnViewModel
//                    {
//                        Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
//                        Value = grpDataItems.Where(x => x.IllnessInjury == true).Sum(d => d.Count)
//                    },
//                    new ColumnViewModel
//                    {
//                        Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
//                        Value = grpDataItems.Where(x => x.Lopc == true).Sum(d => d.Count)
//                    },
//                }
//            };

//            result.Items = result.Items.Where(x => x.Value > 0).OrderByDescending(x => x.Value).ToList();

//            return result;
//        }
//    }
//}
