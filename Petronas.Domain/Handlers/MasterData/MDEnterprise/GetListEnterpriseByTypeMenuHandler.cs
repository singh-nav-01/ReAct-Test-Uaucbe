using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class GetListEnterpriseByTypeMenuHandler : BaseHandler, ICommandHandler<GetListEnterpriseByTypeMenuCommand, List<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetListEnterpriseByTypeMenuHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetListEnterpriseByTypeMenuCommand request)
        {
            var result = await unitOfWork.MDEnterpriseRepository.GetQuery(true)
                            .Where(x => x.EnterpriseByTypeMenu.ToLower().Contains(request.EnterpriseByTypeMenu.ToLower()))
                            .Select(x => new KeyValueViewModel
                            {
                                Id = x.Id.ToString(),
                                IdGuid = x.Id,
                                Name = x.Name,
                                IsChecked = true
                            })
                            .ToListAsync();

            return result;
        }
    }
}
