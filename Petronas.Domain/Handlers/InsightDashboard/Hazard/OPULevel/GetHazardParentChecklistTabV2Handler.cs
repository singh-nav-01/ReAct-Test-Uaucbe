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
    public class GetHazardParentChecklistTabV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardParentChecklistTabCommand, List<HazardParentChecklistTab>>
    {
        public GetHazardParentChecklistTabV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<HazardParentChecklistTab>> ExecuteAsync(GetHazardParentChecklistTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklistName,
                    HazardClassification = d.HazardClassification,

                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request);
            query = query.Where(d => d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
                    || d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

            var result = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName })
                .Select(grp => new HazardParentChecklistTab
                {
                    ParentChecklistId = grp.Key.ParentChecklistId.Value,
                    Organization = grp.Key.ParentChecklistName,
                    Count = grp.Sum(d => d.ReportCount)
                })
                .OrderBy(d => d.Organization)
                .ToList();

            result = result.GroupBy(d => d.Organization.ToUpperInvariant())
                .Select(grp => new HazardParentChecklistTab
                {
                    ParentChecklistId = grp.Select(d => d.ParentChecklistId).FirstOrDefault(),
                    Organization = grp.Key,
                    Count = grp.Sum(d => d.Count),
                }).ToList();

            return result;
        }
    }
}
