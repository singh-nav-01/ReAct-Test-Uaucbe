using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.InsightDashboard.Favorite;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.InsightDashboard.Favorite
{
    public class DeleteFavoriteByIdHandler : BaseHandler, ICommandHandler<FavoriteDeleteByIdCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;

        public DeleteFavoriteByIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(FavoriteDeleteByIdCommand request)
        {
            var currentUserId = _signInManager.CurrentUserId;

            var isExists = await unitOfWork.FavoriteRepository
                                .GetQuery()
                                .AnyAsync(f => f.UserId == currentUserId
                                                && f.FavoriteId == request.FavoriteId
                                                && f.NameDashboard == request.NameDashboard);

            if (isExists)
            {
                unitOfWork.FavoriteRepository.Delete(x => x.UserId == currentUserId
                                                            && x.FavoriteId == request.FavoriteId
                                                            && x.NameDashboard == request.NameDashboard);

                await unitOfWork.SaveChangesAsync();
            }

            return isExists;
        }
    }
}
