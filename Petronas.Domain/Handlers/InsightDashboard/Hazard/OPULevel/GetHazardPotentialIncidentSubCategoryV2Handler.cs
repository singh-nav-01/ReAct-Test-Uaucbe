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
    public class GetHazardPotentialIncidentSubCategoryV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetHazardPotentialIncidentSubCategoryCommand, GetHazardPotentialIncidentSubCategoryViewModel>
    {
        public GetHazardPotentialIncidentSubCategoryV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<GetHazardPotentialIncidentSubCategoryViewModel> ExecuteAsync(GetHazardPotentialIncidentSubCategoryCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardPotentialIncidentExtensionRepository.GetQuery()
                 .Select(d => new UAUCInsightV2Dto()
                 {
                     ObservationDateTime = d.ObservationDateTime,
                     IsStaff = d.IsStaff,
                     ParentChecklistName = d.ParentChecklistName,
                     ChecklistName = d.ChecklistName,
                     ReportCount = d.ReportCount,

                     IllnessInjury = d.IllnessInjury,
                     FireExplosion = d.FireExplosion,
                     Lopc = d.Lopc,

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

            if (request.ChecklistId.HasValue)
                query = query.Where(x => x.ChecklistId == request.ChecklistId);

            if (request.ChecklistName != null)
                query = query.Where(x => x.ChecklistName.Equals(request.ChecklistName));

            var grpDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
             .Select(grp => new
             {
                 IllnessInjury = grp.Key.IllnessInjury,
                 FireExplosion = grp.Key.FireExplosion,
                 Lopc = grp.Key.Lopc,
                 Count = grp.Sum(d => d.ReportCount)
             })
             .ToList();

            var result = new GetHazardPotentialIncidentSubCategoryViewModel
            {
                Type = "Potential Incident",
                Items = new List<ColumnViewModel>
                {
                    new ColumnViewModel
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                        Value = grpDataItems.Where(x => x.FireExplosion == true).Sum(d => d.Count)
                    },
                    new ColumnViewModel
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                        Value = grpDataItems.Where(x => x.IllnessInjury == true).Sum(d => d.Count)
                    },
                    new ColumnViewModel
                    {
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                        Value = grpDataItems.Where(x => x.Lopc == true).Sum(d => d.Count)
                    },
                }
            };

            result.Items = result.Items.Where(x => x.Value > 0).OrderByDescending(x => x.Value).ToList();

            return result;
        }
    }
}
