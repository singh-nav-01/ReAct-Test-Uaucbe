using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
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
    public class GetMDEnterpriseTreeForCurrentUserHandler : BaseHandler, ICommandHandler<GetMdEnterpriseTreeForCurrentUserCommand, TreeNodeViewModel>
    {
        private IApplicationSignInManager _signInManager;
        public GetMDEnterpriseTreeForCurrentUserHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<TreeNodeViewModel> ExecuteAsync(GetMdEnterpriseTreeForCurrentUserCommand request)
        {
            var currentUser = _signInManager.CurrentUser;
            if (!currentUser.MdEnterpriseIds.Any()) return new TreeNodeViewModel();

            //get all enterprises
            var lstAllEnterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(m => new TreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    EnterpriseTypeName = m.EnterpriseType.Name,
                    ParentId = m.EnterpriseParentId,
                    IsDisabled = true
                })
                .ToListAsync();

            //get list relatedIds
            var listOpuIds = lstAllEnterprises
                .Where(m => currentUser.MdEnterpriseIds.Contains(m.Id))
                .Select(m => m.Id)
                .ToList();
            var listRelatedIds = listOpuIds.ToList();
            GetListRelatedIds(lstAllEnterprises, listOpuIds, ref listRelatedIds);

            //get location tree
            var lstRelatedEnterprises = lstAllEnterprises
                .Where(m => listRelatedIds.Contains(m.Id))
                .ToList();

            foreach (var item in lstRelatedEnterprises)
            {
                if (listOpuIds.Contains(item.Id))
                {
                    item.IsDisabled = false;
                }
            }

            // set parentId = PETRONAS GROUP to show in hierarchy as BU

            var group = lstRelatedEnterprises.FirstOrDefault(t =>
                t.Name == Core.Common.Constant.EnterpriseName.PetronasGroup && !t.ParentId.HasValue);

            if (group != null)
            {
                var lstOpuToChangeLevel = lstRelatedEnterprises.Where(t =>
                    t.Name == Petronas.Core.Common.Constant.EnterpriseName.Home ||
                    t.Id == Guid.Parse(CommonHelper.GetAppSetting(Constant.Configuration.KLCCUHId)));
                foreach (var opu in lstOpuToChangeLevel)
                {
                    opu.ParentId = group.Id;
                }
            }

            var result = lstRelatedEnterprises
                .Where(m => m.ParentId == null)
                .Select(r => new TreeNodeViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    EnterpriseTypeName = r.EnterpriseTypeName,
                    ParentId = Guid.Empty,
                    IsDisabled = r.IsDisabled
                })
                .FirstOrDefault();

            if (result != null)
            {
                result.Children = EnterpriseLocationHelper.GetChildEnterpriseForTree(lstRelatedEnterprises, result);
            }

            return result;
        }

        private void GetListRelatedIds(List<TreeNodeViewModel> lstEnterprises,
            List<Guid> listRelatedIds, ref List<Guid> result)
        {
            var listNewRelatedIds = lstEnterprises
                .Where(m => listRelatedIds.Contains(m.Id)
                            && m.ParentId.HasValue
                            && !listRelatedIds.Contains(m.ParentId.Value))
                .Select(m => m.ParentId.Value)
                .Distinct()
                .ToList();

            if (listNewRelatedIds.Any())
            {
                result.AddRange(listNewRelatedIds);
                GetListRelatedIds(lstEnterprises, listNewRelatedIds, ref result);
            }
        }
    }
}
