using Petronas.Domain.Commands.InsightDashboard.Favorite;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.InsightDashboard
{
    public interface IFavoriteService
    {
        Task<bool> CreateAsync(FavoriteCreateCommand command);
        Task<bool> DeleteAsync(FavoriteDeleteByIdCommand command);
        Task<List<FavoriteViewModel>> GetListFavoriteAsync(GetListFavoriteCommand command);
    }
}
