using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Priority
{
    public class SearchPriorityHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<PriorityViewModel>>
    {
        #region Constructor

        public SearchPriorityHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        #endregion

        #region Methods

        public PaginatedResult<PriorityViewModel> Execute(SearchCommand request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///     Retrieve list of priorities using specific conditions.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PaginatedResult<PriorityViewModel>> ExecuteAsync(SearchCommand request)
        {
            var priorities = unitOfWork.PriorityRepository.GetQuery(request.IncludeInactive);

            //filter data
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                priorities = priorities.Where(c => c.Name.Contains(request.Keyword));
            }

            if (request.IsActive.HasValue)
            {
                priorities = priorities.Where(c => c.IsActive == request.IsActive.Value);
            }

            if (request.Name != null)
            {
                priorities = priorities.Where(c => c.Name.Contains(request.Name));
            }

            //get result
            var totalCount = await priorities.CountAsync();

            var selectedPriorities = priorities
                .Select(m => new PriorityViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    DurationCategory = m.DurationCategory,
                    Duration = m.Duration,
                    IsActive = m.IsActive,
                    UpdatedAt = m.UpdatedAt
                    //IsActive = s.IsActive
                });

            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                selectedPriorities = selectedPriorities.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                selectedPriorities = selectedPriorities.OrderBy(o => o.Name);
            }

            var results = selectedPriorities;
            if (request.PageSize != 0)
            {
                results = selectedPriorities.Skip(request.PageNumber * request.PageSize).Take(request.PageSize);
            }

            return new PaginatedResult<PriorityViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results.ToList());
        }

        #endregion
    }
}