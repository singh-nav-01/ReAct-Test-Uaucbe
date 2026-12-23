using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserRolesHandler : BaseHandler, ICommandHandler<GetUserRolesCommand, IEnumerable<string>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetUserRolesHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<string>> ExecuteAsync(GetUserRolesCommand request)
        {
            var result = _signInManager.CurrentUser.ListUserRoles;
            return result;
        }
    }
}