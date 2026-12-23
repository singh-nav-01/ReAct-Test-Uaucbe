using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SearchUaucAnalyticZetoHandler : BaseHandler, ICommandHandler<SearchUaucAnalyticZetoCommand, PaginatedResult<UaucAnalyticZetoItemViewModel>>
    {
        #region Constructor

        public SearchUaucAnalyticZetoHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<PaginatedResult<UaucAnalyticZetoItemViewModel>> ExecuteAsync(SearchUaucAnalyticZetoCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            var query = unitOfWork.UAUCAnalyticZetoRepository.GetQuery()
                .Select(x => new UaucAnalyticZetoItemViewModel
                {
                    Id = x.Id,
                    Description = x.ZetoDescription,
                    ImgUrl = x.Image,
                    IsActiveMisc = x.IsActiveMisc,
                    MiscImgUrl = x.MiscImage,
                    IsActive = true,
                    UpdatedAt = x.UpdatedAt,
                });

            #region Order

            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                query = query.OrderByDescending(o => o.UpdatedAt);
            }

            #endregion

            var totalCount = query.Count();
            var listItems = query.Skip(pageIndex * request.PageSize).Take(request.PageSize).ToList();

            return new PaginatedResult<UaucAnalyticZetoItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
