using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class TriggerTypeLevelCheckListHandler : BaseHandler, ICommandHandler<TriggerTypeLevelCheckListCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public TriggerTypeLevelCheckListHandler(IPetronasUnitOfWork uniOfWork, IApplicationSignInManager signInManager) :
       base(uniOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(TriggerTypeLevelCheckListCommand request)
        {
            var mdCheckLists = unitOfWork.MDCheckListRepository.GetQuery(true);

            var lstCheckList = mdCheckLists.Where(c => c.ParentEnterpriseChecklistId == null);

            foreach (var checkList in lstCheckList)
            {
                string typelevel = GetTypeLevelCheckList(checkList.NewMdEnterpriseId);

                checkList.TypeLevel = typelevel;

                unitOfWork.MDCheckListRepository.UpdateWithoutLog(checkList);

                //update list child
                var lstCheckListIds = new List<Guid>();
                var childCheckListIds = UaucReportCheckListHelper.GetAllChildCheckList(unitOfWork, lstCheckListIds, checkList.Id);

                foreach (var item in childCheckListIds)
                {
                    var checkListItem = mdCheckLists.FirstOrDefault(c => c.Id == item);
                    if (checkListItem != null)
                    {
                        checkListItem.TypeLevel = typelevel;
                        unitOfWork.MDCheckListRepository.UpdateWithoutLog(checkListItem);
                    }
                }
            }

            await unitOfWork.SaveChangesAsync();

            return true;

        }

        private string GetTypeLevelCheckList(Guid mdEnterpriseId)
        {
            var mdEnterpriseGroupId = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId == null).Select(c => c.Id).FirstOrDefault();

            var allMdEnterpriseParentIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => c.EnterpriseParentId.HasValue).Select(c => c.EnterpriseParentId.Value).ToList();

            var allMdEnterpriseOpudIds = unitOfWork.MDEnterpriseRepository.GetQuery(true)
                .Where(c => !allMdEnterpriseParentIds.Contains(c.Id)).Select(c => c.Id).ToList();

            var typelevel = String.Empty;
            if (mdEnterpriseId == mdEnterpriseGroupId)
            {
                typelevel = Constant.TypeLevelCheckList.Group;
            }
            else if (allMdEnterpriseOpudIds.Contains(mdEnterpriseId))
            {
                typelevel = Constant.TypeLevelCheckList.OPU;
            }
            else
            {
                typelevel = Constant.TypeLevelCheckList.BU;
            }
            return typelevel;
        }
    }
}
