using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class SearchAllRoleAsyncHandler : BaseHandler, ICommandHandler<SearchRoleCommand, PaginatedResult<RoleViewModel>>
    {

        public SearchAllRoleAsyncHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginatedResult<RoleViewModel>> ExecuteAsync(SearchRoleCommand request)
        {
            var repository = unitOfWork.RoleRepository;
            var q = repository.GetQuery(true);

            var totalCount = await q.CountAsync();

            var query = q.Select(role => new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name
            });

            var results = await query.ToListAsync();

            return new PaginatedResult<RoleViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
