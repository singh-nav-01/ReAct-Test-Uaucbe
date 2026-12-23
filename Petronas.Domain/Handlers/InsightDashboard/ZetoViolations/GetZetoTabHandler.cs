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
//    public class GetZetoTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetZetoTabCommand, List<ZetoTabViewModel>>
//    {
//        public GetZetoTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<ZetoTabViewModel>> ExecuteAsync(GetZetoTabCommand request)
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

//            var result = new List<ZetoTabViewModel>();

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
//                            Total = grp.Count()
//                        }).ToList();

//                    foreach (var item in buItems)
//                    {
//                        var data = new ZetoTabViewModel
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
//                           Total = grp.Count()
//                       }).ToList();

//                    foreach (var item in opuItems)
//                    {
//                        var data = new ZetoTabViewModel()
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

//            #region Fake Data
//            //var result = new List<ZetoViolationsTabViewModel>()
//            //{
//            //    new ZetoViolationsTabViewModel() { Organization = "Upstream", Total = 200 },
//            //    new ZetoViolationsTabViewModel() { Organization = "Downstream", Total = 200 },
//            //    new ZetoViolationsTabViewModel() { Organization = "PD&T", Total = 200 },
//            //    new ZetoViolationsTabViewModel() { Organization = "Others", Total = 200 },
//            //    new ZetoViolationsTabViewModel() { Organization = "MISC", Total = 200 },
//            //    new ZetoViolationsTabViewModel() { Organization = "Other Desc", Total = 200 },
//            //};
//            #endregion

//            return result;
//        }
//    }
//}

