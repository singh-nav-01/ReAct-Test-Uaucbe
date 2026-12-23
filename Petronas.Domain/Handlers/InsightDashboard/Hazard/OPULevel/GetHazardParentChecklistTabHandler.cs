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
//    public class GetHazardParentChecklistTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardParentChecklistTabCommand, List<HazardParentChecklistTab>>
//    {
//        public GetHazardParentChecklistTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<HazardParentChecklistTab>> ExecuteAsync(GetHazardParentChecklistTabCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistId = d.ParentChecklistId,
//                    ParentChecklistName = d.ParentChecklist.Name,
//                    HazardClassification = d.ParentChecklist.Type,

//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,

//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            query = query.Where(d => d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
//                    || d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

//            query = this.ApplyFilter(query, request);

//            var result = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName })
//                .Select(grp => new HazardParentChecklistTab
//                {
//                    ParentChecklistId = grp.Key.ParentChecklistId.Value,
//                    Organization = grp.Key.ParentChecklistName,
//                    Count = grp.Select(d => d.ReportId).Distinct().Count()
//                })
//                .OrderByDescending(d => d.Organization)
//                .ToList();

//            return result;
//        }
//    }
//}
