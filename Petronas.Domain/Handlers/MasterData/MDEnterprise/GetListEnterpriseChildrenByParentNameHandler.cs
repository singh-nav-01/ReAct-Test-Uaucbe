using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class GetListEnterpriseChildrenByParentNameHandler : BaseHandler, ICommandHandler<GetListEnterpriseChildrenByParentNameCommand, List<KeyValueViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public GetListEnterpriseChildrenByParentNameHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetListEnterpriseChildrenByParentNameCommand request)
        {
            //var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
            //    .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();

            //var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
            //    .Where(c => !allMdEnterpriseParentIds.Contains(c.Id)).Select(c => c.Id).ToList();

            var listEnterpriseChildrenId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseNameParent(unitOfWork, request.OpuNameParent);

            var listEnterpriseChildren = unitOfWork.MDEnterpriseRepository.GetQuery(true).Where(c => listEnterpriseChildrenId.Contains(c.Id)).Select(c => c);

            var result = await listEnterpriseChildren.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).OrderBy(c => c.Name).ToListAsync();

            return result;
        }
    }
}
