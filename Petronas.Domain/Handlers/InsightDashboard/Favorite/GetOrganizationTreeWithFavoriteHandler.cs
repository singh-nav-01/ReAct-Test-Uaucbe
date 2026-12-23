using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.InsightDashboard.Favorite;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.InsightDashboard.Favorite
{
    public class GetOrganizationTreeWithFavoriteHandler : BaseHandler, ICommandHandler<GetOrganizationTreeCommand, DashboardTreeNodeWithFavoriteViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly ICommandProcessor _commandProcessor;
        public GetOrganizationTreeWithFavoriteHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager,
            ICommandProcessor commandProcessor) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _commandProcessor = commandProcessor;
        }

        public async Task<DashboardTreeNodeWithFavoriteViewModel> ExecuteAsync(GetOrganizationTreeCommand request)
        {
            var enterprise = await _commandProcessor.ProcessAsync<GetOrganizationTreeCommand, DashboardTreeNodeViewModel>(request);

            if (enterprise == null) return new DashboardTreeNodeWithFavoriteViewModel();

            var currentUserId = _signInManager.CurrentUserId;

            //get list favorite
            var lstFavoriteId = await unitOfWork.FavoriteRepository
                                        .GetQuery()
                                        .Where(x => x.UserId == currentUserId
                                                    && x.NameDashboard == request.NameDashboard)
                                        .Select(x => x.FavoriteId).ToListAsync();

            var results = new DashboardTreeNodeWithFavoriteViewModel
            {
                Id = enterprise.Id,
                Name = enterprise.Name,
                Order = enterprise.Order,
                TypeName = enterprise.TypeName,
                ColorCode = enterprise.ColorCode,
                IsLocation = enterprise.IsLocation,
                IsPeople = enterprise.IsPeople,
                IsActivity = enterprise.IsActivity,
                IsEntity = enterprise.IsEntity,
                ParentId = enterprise.ParentId,
                IsFavorite = enterprise.IsFavorite,
            };

            results.Children = GetEnterpriseChildTree(enterprise.Children, lstFavoriteId);

            return results;
        }

        private List<DashboardTreeNodeViewModel> GetEnterpriseChildTree(List<DashboardTreeNodeViewModel> lstEnterprise, List<System.Guid?> lstFavoriteId)
        {
            foreach (var item in lstEnterprise)
            {
                var isFavorite = lstFavoriteId.Any(x => x == item.Id);

                if (isFavorite)
                    item.IsFavorite = isFavorite;

                GetEnterpriseChildTree(item.Children, lstFavoriteId);
            }

            return lstEnterprise;
        }
    }
}
