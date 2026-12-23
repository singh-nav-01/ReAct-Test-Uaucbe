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
    public class GetNearRepeatOpuPotentialInidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatPotentialInidentCommand, NearRepeatOpuPotentialInidentViewModel>
    {
        public GetNearRepeatOpuPotentialInidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<NearRepeatOpuPotentialInidentViewModel> ExecuteAsync(GetNearRepeatPotentialInidentCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    Rid = d.Analytic.Rid,
                    //Duplicate = d.Analytic.Duplicate,
                    Observation = d.Observation,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.Rid > 0);
            //query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
            query = this.ApplyFilter(query, request, false);
            if (!string.IsNullOrEmpty(request.Observation))
                query = query.Where(d => d.Observation == request.Observation);
            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);

            var grpDataItem = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new UAUCInsightIncidentGroupDto()
                {
                    IllnessInjury = grp.Key.IllnessInjury,
                    FireExplosion = grp.Key.FireExplosion,
                    Lopc = grp.Key.Lopc,
                    Count = grp.Count()
                })
                .ToList();

            var result = new NearRepeatOpuPotentialInidentViewModel();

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

            #region Fake Data

            //var result = new NearRepeatColumnChartForOpuViewModel()
            //{
            //    Type = "Potential incident",
            //    Items = new List<ColumnViewModel>()
            //    {
            //        new ColumnViewModel() { Name = "Fire/Explosion", Value = 20 },
            //        new ColumnViewModel() { Name = "Illness/Injury", Value = 17 },
            //        new ColumnViewModel() { Name = "LOPC", Value = 15 },
            //    }
            //};

            #endregion

            return result;
        }
    }
}
