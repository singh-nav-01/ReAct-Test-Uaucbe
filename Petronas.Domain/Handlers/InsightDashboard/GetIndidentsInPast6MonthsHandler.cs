using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetIndidentsInPast6MonthsHandler : BaseInsightDashboardHandler, ICommandHandler<GetIncidentsInPast6MonthsCommand, PaginatedResult<IncidentsInPast6MonthsViewModel>>
    {
        public class IntegratePotentialIncidentCategory
        {
            public const string IllnessInjury = "Injury Illness";
            public const string FireExplosion = "Fire or Explosion";
            public const string Lopc = "LOPC";
        }

        public GetIndidentsInPast6MonthsHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<IncidentsInPast6MonthsViewModel>> ExecuteAsync(GetIncidentsInPast6MonthsCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCIncidentRepository.GetQuery()
                .Select(d => new IncidentsInPast6MonthsViewModel()
                {
                    Date = d.IncidentDateTime,
                    IncidentType = d.IncidentType,
                    Opu = d.OpuName,
                    Location = d.LocationName,
                    Status = d.Status,
                    Summary = d.IncidentDescription,

                    OpuId = d.OpuId,
                    BuId = d.Opu.EnterpriseParent.EnterpriseParentId,
                    Bu2Id = d.Opu.EnterpriseParent.EnterpriseParent.EnterpriseParentId,
                });

            #region Filter
            query = query.Where(d => d.Date >= request.From);
            query = query.Where(d => !string.IsNullOrEmpty(d.Status) && d.Status != Constant.UAUCInsight.IncidentStatus.Draft);
            query = query.Where(d => d.IncidentType.Contains(Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury)
                || d.IncidentType.Contains(Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion)
                || d.IncidentType.Contains(Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentFull)
                || d.IncidentType.Contains(IntegratePotentialIncidentCategory.IllnessInjury)
                || d.IncidentType.Contains(IntegratePotentialIncidentCategory.FireExplosion)
                || d.IncidentType.Contains(IntegratePotentialIncidentCategory.Lopc));
            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.Bu2Id == request.BuId);
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                // Get all Name Location
                var lstLocationName = unitOfWork.MDLocationRepository.GetQuery(d => d.Id == request.LocationId || request.LocationLeafIds.Contains(d.Id))
                    .Select(d => d.Name)
                    .ToList();
                query = query.Where(d => lstLocationName.Contains(d.Location));
            }

            // Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                query = query.OrderByDescending(d => d.Date);
            }

            var items = query.Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            #endregion

            #region Fake Data
            //var today = DateTime.Today;

            //IEnumerable<IndidentsInPast6MonthsViewModel> items = new List<IndidentsInPast6MonthsViewModel>()
            //{
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(-3), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(-2), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "closed", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(-1), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(0), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(1), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(2), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //    new IndidentsInPast6MonthsViewModel()
            //    {
            //        Date = today.AddDays(3), IncidentType = "Fire/Explosion", Opu= "PCG", Location= "Dock",
            //        Status= "open", Summary= "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry"
            //    },
            //};
            #endregion

            return new PaginatedResult<IncidentsInPast6MonthsViewModel>(request.PageNumber, request.PageSize, query.Count(), items);
        }
    }
}