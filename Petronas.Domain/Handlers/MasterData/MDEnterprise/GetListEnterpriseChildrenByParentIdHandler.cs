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
    public class GetListEnterpriseChildrenByParentIdHandler : BaseHandler, ICommandHandler<GetListEnterpriseChildrenByParentIdCommand, List<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetListEnterpriseChildrenByParentIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetListEnterpriseChildrenByParentIdCommand request)
        {
            //var listEnterpriseChildrenId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, request.OpuIdParent);

            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var lstParentIds = unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.EnterpriseParentId.HasValue)
                .Select(t => t.EnterpriseParentId.Value).ToList();

            var listEnterpriseChildren =
                unitOfWork.MDEnterpriseRepository.GetQuery(true)
                    .Where(c => !lstParentIds.Contains(c.Id) && c.Id != currentOpuId);

            var result = await listEnterpriseChildren.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).OrderBy(c => c.Name).ToListAsync();

            return result;
        }
    }
}
