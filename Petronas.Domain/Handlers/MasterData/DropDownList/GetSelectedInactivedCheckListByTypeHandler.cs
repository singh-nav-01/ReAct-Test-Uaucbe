using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetSelectedInactivedCheckListByTypeHandler : BaseHandler,
        ICommandHandler<GetSelectedInactivedCheckListByTypeCommand, Dictionary<string, string>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetSelectedInactivedCheckListByTypeHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<Dictionary<string, string>> ExecuteAsync(GetSelectedInactivedCheckListByTypeCommand request)
        {

            var uaucReportCheckList = await unitOfWork.UAUCReportChecklistRepository
                .GetQuery().Where(x => x.UAUCReportId == request.UAUCReportId)
                .Select(x => x.ChecklistId).ToListAsync();

            var mdEnterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.UAUCReportId.HasValue)
            {
                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId.Value);

                if (uaucReport != null)
                {
                    mdEnterpriseId = uaucReport.MDEnterpriseId;
                }
            }

            if (request.Type.Equals(Constant.UAUC.HazardClassification.SafeObservation))
            {
                request.Type = Constant.UAUC.HazardClassification.SafeAct;
            }

            var checklistQuery = unitOfWork.MDCheckListRepository.GetQuery(true)
                .Where(c => c.Type == request.Type)
                .OrderBy(c => c.Name);

            var lstCheckListByEnterprise =
                await UaucReportCheckListHelper.GetCheckListByEnterprise(unitOfWork, _signInManager, checklistQuery,
                    mdEnterpriseId, true);

            var listSelectedInActivedCheckLists = lstCheckListByEnterprise.Where(x => (uaucReportCheckList.Contains(x.Id) && !x.IsActive) ||
                                                            (uaucReportCheckList.Contains(x.Id)
                                                            && x.ParentId.HasValue
                                                            && !lstCheckListByEnterprise.FirstOrDefault(y => y.Id == x.ParentId.Value).IsActive))
                                                            .ToList();

            var listSelectedInActivedParentCheckLists = listSelectedInActivedCheckLists.Where(t => !t.ParentId.HasValue).ToList();

            var listSelectedInActivedChildCheckLists = listSelectedInActivedCheckLists.Where(t => t.ParentId.HasValue).ToList();

            var resultDic = new Dictionary<string, string>();

            listSelectedInActivedCheckLists.ForEach(checkList =>
            {
                // parent checklist
                if (!checkList.ParentId.HasValue && !resultDic.ContainsKey(checkList.Name))
                {
                    resultDic.Add(checkList.Name.Trim(), string.Empty);
                }

                // child checklist
                if (checkList.ParentId.HasValue)
                {
                    if (resultDic.ContainsKey(checkList.ParentName.Trim()))
                    {
                        if (string.IsNullOrEmpty(resultDic[checkList.ParentName.Trim()]))
                        {
                            resultDic[checkList.ParentName.Trim()] = checkList.Name;
                        }
                        else
                        {
                            resultDic[checkList.ParentName.Trim()] = resultDic[checkList.ParentName.Trim()] + ", " + checkList.Name;
                        }
                    }
                    else
                    {
                        resultDic.Add(checkList.ParentName.Trim(), checkList.Name);
                    }
                }
            });

            return resultDic;
        }
    }
}
