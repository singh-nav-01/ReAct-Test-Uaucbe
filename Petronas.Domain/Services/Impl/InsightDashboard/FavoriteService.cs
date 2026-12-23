using Petronas.Core.Command;
using Petronas.Domain.Commands.InsightDashboard.Favorite;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class FavoriteService : BaseService, IFavoriteService
    {
        public FavoriteService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(FavoriteCreateCommand request)
        {
            return commandProcessor.ProcessAsync<FavoriteCreateCommand, bool>(request);
        }

        public Task<bool> DeleteAsync(FavoriteDeleteByIdCommand request)
        {
            return commandProcessor.ProcessAsync<FavoriteDeleteByIdCommand, bool>(request);
        }

        public Task<List<FavoriteViewModel>> GetListFavoriteAsync(GetListFavoriteCommand request)
        {
            return commandProcessor.ProcessAsync<GetListFavoriteCommand, List<FavoriteViewModel>>(request);
        }
    }
}
