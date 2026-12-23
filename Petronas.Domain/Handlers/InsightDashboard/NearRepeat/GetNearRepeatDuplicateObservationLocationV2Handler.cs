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
    public class GetNearRepeatDuplicateObservationLocationHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDuplicateObservationLocationCommand, List<ObservationLocationModel>>
    {
        public GetNearRepeatDuplicateObservationLocationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<ObservationLocationModel>> ExecuteAsync(GetNearRepeatDuplicateObservationLocationCommand request)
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
                    Observation = d.Observation,
                    Duplicate = d.Duplicate,
                    IsStaff = d.IsStaff,
                    ReportCount = d.ReportCount,

                    LocationId = d.LocationId,
                    LocationName = d.Location.Name,
                    OpuId = d.OpuId,
                    BuId = d.BuId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = this.ApplyFilterV2(query, request, false);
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
            switch (request.PotentialIncidentCategory2)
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

            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate);

            var result = new List<ObservationLocationModel>();

            result = query.GroupBy(d => new { d.LocationId, d.LocationName, d.Observation })
                .Select(grp => new ObservationLocationModel()
                {
                    LocationId = grp.Key.LocationId,
                    LocationName = grp.Key.LocationName,
                    Observation = grp.Key.Observation,
                    Count = grp.Sum(d => d.ReportCount)
                })
                .OrderByDescending(d => d.Count)
                .Take(20)
                .ToList();

            result = result.Where(x => x.Count > 0).ToList();

            #region Fake Data
            //var tempBuId = Guid.NewGuid();
            //var result = new List<NearRepeatDuplicateTabViewModel>()
            //{
            //    new NearRepeatDuplicateTabViewModel() {
            //        BuId = tempBuId,
            //        Organization = "Upstream",
            //        Count = 24,
            //        ObservationLocations = new List<ObservationLocationModel>()
            //        {
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Scatteerd/left Object",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "ANGSI",
            //                Count = 1
            //            },
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Water Pondong",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "BEKOK",
            //                Count = 5
            //            },
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Crroded Support",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "DUYONG",
            //                Count = 1
            //            },
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Loosse Swafsing",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "TANGGA BOUCT",
            //                Count = 1
            //            },
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Impova Starage of PPE",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "SEPAT",
            //                Count = 1
            //            },
            //            new ObservationLocationModel()
            //            {
            //                BuId = tempBuId,
            //                Observation = "Corroded Srating",
            //                LocationId = Guid.NewGuid(),
            //                LocationName = "TIONG",
            //                Count = 1
            //            },
            //        },
            //    },
            //    new NearRepeatDuplicateTabViewModel() { Organization = "Downstream", Count = 14 },
            //    new NearRepeatDuplicateTabViewModel() { Organization = "PD&T", Count = 5 },
            //    new NearRepeatDuplicateTabViewModel() { Organization = "Others", Count = 23 },
            //    new NearRepeatDuplicateTabViewModel() { Organization = "MISC", Count = 12 },
            //    new NearRepeatDuplicateTabViewModel() { Organization = "Property", Count = 10 },
            //};
            #endregion

            return result;
        }
    }
}

