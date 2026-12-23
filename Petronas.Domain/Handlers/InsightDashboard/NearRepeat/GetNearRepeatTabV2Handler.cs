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
    public class GetNearRepeatTabV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatTabCommand, List<NearRepeatTabViewModel>>
    {
        public GetNearRepeatTabV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<NearRepeatTabViewModel>> ExecuteAsync(GetNearRepeatTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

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

            if (request.ParentChecklistName != null)
                query = query.Where(d => d.MutiParentChecklistNames.Contains(";" + request.ParentChecklistName + ";"));

            var result = new List<NearRepeatTabViewModel>();

            #region Filter by Tab

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(x => x.BuId != null);
                    var grpItems = query.GroupBy(d => d.BuId)
                        .Select(grp => new
                        {
                            BuId = grp.Key,
                            Total = grp.Sum(d => d.ReportCount)
                        }).ToList();

                    foreach (var buItem in buItems)
                    {
                        var itemsByBU = grpItems.Where(grp => grp.Total > 0 && grp.BuId == buItem.Id);
                        var tabModel = new NearRepeatTabViewModel()
                        {
                            BuId = buItem.Id,
                            Organization = buItem.Name,
                            Count = itemsByBU.Sum(x => x.Total)
                        };

                        result.Add(tabModel);
                    }
                    break;

                case Constant.UAUCInsight.TabName.BU:
                    if (request.BuId == null) return result;

                    // Get all OPU
                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUItems = query.GroupBy(d => d.OpuId)
                       .Select(grp => new
                       {
                           OpuId = grp.Key,
                           Total = grp.Sum(d => d.ReportCount)
                       }).ToList();

                    foreach (var opuItem in opuItems)
                    {
                        var itemsByOPU = grpOPUItems.Where(grp => grp.Total > 0 && grp.OpuId == opuItem.Id);
                        var tabModel = new NearRepeatTabViewModel()
                        {
                            OpuId = opuItem.Id,
                            Organization = opuItem.Name,
                            Count = itemsByOPU.Sum(x => x.Total)
                        };

                        result.Add(tabModel);
                    }
                    break;
            }

            #endregion

            result = result.Where(x => x.Count > 0).ToList();

            #region Fake Data
            //var result = new List<NearRepeatTabViewModel>()
            //{
            //    new NearRepeatTabViewModel() { Organization = "Upstream", Total = 200 },
            //    new NearRepeatTabViewModel() { Organization = "Downstream", Total = 200 },
            //    new NearRepeatTabViewModel() { Organization = "PD&T", Total = 200 },
            //    new NearRepeatTabViewModel() { Organization = "Others", Total = 200 },
            //    new NearRepeatTabViewModel() { Organization = "MISC", Total = 200 },
            //    new NearRepeatTabViewModel() { Organization = "Other Desc", Total = 200 },
            //};
            #endregion

            return result;
        }
    }
}

