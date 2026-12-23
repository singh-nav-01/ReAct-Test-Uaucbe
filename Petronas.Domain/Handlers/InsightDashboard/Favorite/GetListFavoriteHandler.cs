using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.InsightDashboard.Favorite;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.InsightDashboard.Favorite
{
    public class GetListFavoriteHandler : BaseHandler, ICommandHandler<GetListFavoriteCommand, List<FavoriteViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetListFavoriteHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<List<FavoriteViewModel>> ExecuteAsync(GetListFavoriteCommand request)
        {
            var currentUserId = _signInManager.CurrentUserId;

            var lstFavorite = unitOfWork.FavoriteRepository
                                    .GetQuery(x => x.UserId == currentUserId
                                                && x.FavoriteId.HasValue
                                                && x.NameDashboard == request.NameDashboard);

            var lstFavoriteId = lstFavorite.Select(x => x.FavoriteId).ToList();

            var lstLocation = unitOfWork.MDLocationRepository.GetQuery(x => lstFavoriteId.Contains(x.Id))
                                        .Select(x => new KeyValueViewModel { IdGuid = x.Id, Name = x.Name });

            var lstEnterprise = unitOfWork.MDEnterpriseRepository.GetQuery(x => lstFavoriteId.Contains(x.Id))
                                        .Select(x => new KeyValueViewModel { IdGuid = x.Id, Name = x.Name });

            var lstFavoriteTemp = lstLocation.Concat(lstEnterprise);

            var results = await lstFavorite.Join(lstFavoriteTemp,
                            f => f.FavoriteId,
                            lne => lne.IdGuid,
                            (f, lne) => new FavoriteViewModel
                            {
                                Id = f.Id,
                                FavoriteId = f.FavoriteId.Value,
                                FavoriteName = lne.Name
                            })
                            .ToListAsync();

            return results;
        }
    }
}
