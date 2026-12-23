using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetZetoPotentialIncidentV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetZetoPotentialIncidentCommand, ZetoPotentialIncidentViewModel>
    {
        public GetZetoPotentialIncidentV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ZetoPotentialIncidentViewModel> ExecuteAsync(GetZetoPotentialIncidentCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            // Optimize Zeto query: should get from Analytic table
            var query = unitOfWork.SummaryZetoPotentialIncidentRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,
                    PotentialZetoId = d.ZetoId,
                    ZetoDescription = d.Zeto.ZetoDescription,
                    IsActiveMisc = d.Zeto.IsActiveMisc,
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
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);

            if (request.PotentialZetoId != null)
                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);

            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);

            var grpDataItem = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new UAUCInsightIncidentGroupDto()
                {
                    IllnessInjury = grp.Key.IllnessInjury,
                    FireExplosion = grp.Key.FireExplosion,
                    Lopc = grp.Key.Lopc,
                    Count = grp.Sum(d => d.ReportCount)
                })
                .ToList();

            var result = new ZetoPotentialIncidentViewModel();

            result.Items.Add(new ColumnViewModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                Value = grpDataItem.Where(d => d.IllnessInjury == true).Sum(d => d.Count)
            });
            result.Items.Add(new ColumnViewModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                Value = grpDataItem.Where(d => d.FireExplosion == true).Sum(d => d.Count)
            });
            result.Items.Add(new ColumnViewModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                Value = grpDataItem.Where(d => d.Lopc == true).Sum(d => d.Count)
            });
            result.Items = result.Items.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ToList();

            return result;
        }
    }
}
