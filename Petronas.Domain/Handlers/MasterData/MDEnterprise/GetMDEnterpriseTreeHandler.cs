using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class GetMDEnterpriseTreeHandler : BaseHandler, ICommandHandler<GetMdEnterpriseTreeByEnterpriseCommand, TreeNodeViewModel>
    {
        private IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        public GetMDEnterpriseTreeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<TreeNodeViewModel> ExecuteAsync(GetMdEnterpriseTreeByEnterpriseCommand request)
        {
            var opuIds = _signInManager.ListSelectedOpuIds;
            bool isIncludeInActive = !request.ShouldGetActiveOnly;

            var query = unitOfWork.MDEnterpriseRepository.GetQuery(isIncludeInActive);

            var lstEnterprise = await query
                .Select(m => new TreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    EnterpriseTypeName = m.EnterpriseType.Name,
                    ParentId = m.EnterpriseParentId,
                    ColorCode = m.ColorCode,
                    IsLocation = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsLocation : false,
                    IsPeople = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsPeople : false,
                    IsActivity = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsActivity : false,
                    IsEntity = m.QualityCheckingCriteria != null ? m.QualityCheckingCriteria.IsEntity : false,
                    EnterpriseByTypeMenu = m.EnterpriseByTypeMenu

                })
                .ToListAsync();

            var result = lstEnterprise
                .Where(m => (request.EnterpriseId.HasValue && m.Id == request.EnterpriseId.Value)
                || m.ParentId == null)
                .Select(r => new TreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    EnterpriseTypeName = r.EnterpriseTypeName,
                    ParentId = Guid.Empty,
                    ColorCode = r.ColorCode,
                    IsLocation = r.IsLocation,
                    IsPeople = r.IsPeople,
                    IsActivity = r.IsActivity,
                    IsEntity = r.IsEntity,
                })
                .FirstOrDefault();

            if (request.ShouldGetCurrentOpuOnly && result.Id != opuIds.FirstOrDefault())
            {
                result.IsDisabled = true;
            }

            if (result != null)
            {
                var currentUser = _signInManager.CurrentUser;
                var isInRoleSystemAdmin = currentUser != null ? await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.SystemAdministrator) : false;
                var listOpuIds = opuIds;
                if (isInRoleSystemAdmin)
                {
                    listOpuIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, opuIds.FirstOrDefault());
                }
                result.Children = EnterpriseLocationHelper.GetChildEnterpriseForTree(lstEnterprise, result, request.ShouldGetCurrentOpuOnly, listOpuIds);

               // DisableEnterpriseWUpstream(result.Children, true);

            }

            return result;
        }

        private static void DisableEnterpriseWUpstream(List<TreeNodeViewModel> lstChild, bool isRoot)
        {
            foreach (var item in lstChild)
            {
                if (isRoot && item.Name != "Upstream")
                    continue;

                if (item.EnterpriseTypeName == "OPU")
                    item.IsDisableEnterprise = true;

                if (item != null && item.Children != null)
                    DisableEnterpriseWUpstream(item.Children, false);
            }
        }
    }
}
