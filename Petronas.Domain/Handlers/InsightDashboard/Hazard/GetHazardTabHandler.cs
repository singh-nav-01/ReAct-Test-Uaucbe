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
//    public class GetHazardTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardTabCommand, List<HazardTabViewModel>>
//    {
//        public GetHazardTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<HazardTabViewModel>> ExecuteAsync(GetHazardTabCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistId = d.ParentChecklistId,

//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,

//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            // When user click on bar chart
//            if (request.ParentChecklistId != null)
//                query = query.Where(x => x.ParentChecklistId == request.ParentChecklistId);
//            query = this.ApplyFilter(query, request);

//            var result = new List<HazardTabViewModel>();

//            #region Filter by Tab

//            switch (request.TabName)
//            {
//                case Constant.UAUCInsight.TabName.CORPORATION:
//                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
//                        .Select(d => new
//                        {
//                            d.Id,
//                            d.Name
//                        }).OrderBy(o => o.Name).ToList();

//                    query = query.Where(x => x.BuId != null);
//                    var grpItems = query.GroupBy(d => d.BuId)
//                        .Select(grp => new
//                        {
//                            BuId = grp.Key,
//                            Total = grp.Select(d => d.ReportId).Distinct().Count()
//                        }).ToList();

//                    foreach (var item in buItems)
//                    {
//                        var data = new HazardTabViewModel
//                        {
//                            BuId = item.Id,
//                            Organization = item.Name,
//                            Count = grpItems.Where(grp => grp.BuId == item.Id).Sum(x => x.Total)
//                        };

//                        result.Add(data);
//                    }
//                    break;

//                case Constant.UAUCInsight.TabName.BU:
//                    if (request.BuId == null) return result;

//                    // Get all OPU
//                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
//                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
//                        .Select(d => new
//                        {
//                            d.Id,
//                            d.Name
//                        }).OrderBy(o => o.Name).ToList();

//                    query = query.Where(d => d.OpuId != null);
//                    var grpOPUItems = query.GroupBy(d => d.OpuId)
//                       .Select(grp => new
//                       {
//                           OpuId = grp.Key,
//                           Total = grp.Select(d => d.ReportId).Distinct().Count()
//                       }).ToList();

//                    foreach (var item in opuItems)
//                    {
//                        var data = new HazardTabViewModel
//                        {
//                            OpuId = item.Id,
//                            Organization = item.Name,
//                            Count = grpOPUItems.Where(grp => grp.OpuId == item.Id).Sum(x => x.Total)
//                        };

//                        result.Add(data);
//                    }
//                    break;
//            }

//            #endregion

//            result = result.Where(x => x.Count > 0).ToList();

//            #region fake data

//            //var result = new List<HazardTabViewModel>()
//            //{
//            //    new HazardTabViewModel() { Organization = "Upstream", Total = 200 },
//            //    new HazardTabViewModel() { Organization = "Downstream", Total = 200 },
//            //    new HazardTabViewModel() { Organization = "PD&T", Total = 200 },
//            //    new HazardTabViewModel() { Organization = "Others", Total = 200 },
//            //    new HazardTabViewModel() { Organization = "MISC", Total = 200 },
//            //    new HazardTabViewModel() { Organization = "Other Desc", Total = 200 },
//            //};

//            #endregion

//            return result;
//        }
//    }
//}

