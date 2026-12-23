using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class SearchCheckListHandler : BaseHandler,
        ICommandHandler<SearchCommand, PaginatedResult<CheckListViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchCheckListHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<CheckListViewModel> Execute(SearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<CheckListViewModel>> ExecuteAsync(SearchCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var query = unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(x => !x.ParentId.HasValue && x.NewMdEnterpriseId == opuId);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
                query = query.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                query = query.Where(c => c.IsActive == request.IsActive.Value);

            if (request.Name != null)
            {
                query = query.Where(c => c.Name.Contains(request.Name));
            }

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
