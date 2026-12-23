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
    public class GetHazardChecklistTabV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardChecklistTabCommand, List<HazardChecklistTabViewModel>>
    {
        public GetHazardChecklistTabV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<HazardChecklistTabViewModel>> ExecuteAsync(GetHazardChecklistTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardExtensionRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklistName,

                    ChecklistId = d.ChecklistId,
                    ChecklistName = d.ChecklistName,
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

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ParentChecklistName.Equals(request.ParentChecklistName));

            query = query.Where(d => d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
                    || d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

            var result = query.GroupBy(d => new { d.ChecklistId, d.ChecklistName })
                .Select(grp => new HazardChecklistTabViewModel
                {
                    ChecklistId = grp.Key.ChecklistId.Value,
                    Organization = grp.Key.ChecklistName,
                    Count = grp.Sum(d => d.ReportCount)
                })
                .OrderBy(d => d.Organization)
                .ToList();

            result = result.GroupBy(d => d.Organization.ToUpperInvariant())
                .Select(grp => new HazardChecklistTabViewModel
                {
                    ChecklistId = grp.Select(d => d.ChecklistId).FirstOrDefault(),
                    Organization = grp.Key,
                    Count = grp.Sum(d => d.Count),
                }).ToList();

            return result;
        }
    }
}
