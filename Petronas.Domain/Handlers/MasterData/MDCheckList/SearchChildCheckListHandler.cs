using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class SearchChildCheckListHandler : BaseHandler,
        ICommandHandler<SearchChildCheckListCommand, PaginatedResult<CheckListViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchChildCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<CheckListViewModel> Execute(SearchChildCheckListCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<CheckListViewModel>> ExecuteAsync(SearchChildCheckListCommand request)
        {
            var query = unitOfWork.MDCheckListRepository.GetQuery(true).Where(x => x.ParentId == request.Id && x.ParentId != Guid.Empty);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                query = query.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                query = query.Where(c => c.IsActive == request.IsActive.Value);

            if (request.Name != null)
            {
                query = query.Where(c => c.Name.Contains(request.Name));
            }

            //get result
            var q = query.Select(m =>
                        new CheckListViewModel
                        {
                            Id = m.Id,
                            CheckList = m.Name,
                            Type = m.Type,
                            TypeLevel = m.TypeLevel,
                            Description = m.Description,
                            UpdatedAt = m.UpdatedAt,
                            UpdatedBy = m.UpdatedBy.DisplayName,
                            IsActive = m.IsActive,
                            ParentId = m.ParentId,
                            ColorCode = m.ColorCode,
                            ParentName = m.Parent.Name
                        });

            var totalCount = q.Count();

            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.CheckList);

            var results = q.Skip(request.PageNumber * request.PageSize).Take(request.PageSize).ToList();

            return new PaginatedResult<CheckListViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results);
        }
    }
}
