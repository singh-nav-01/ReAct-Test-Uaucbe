using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class GetAllCheckListByTypeAndUaucReportIdHandler : BaseHandler,
        ICommandHandler<GetAllCheckListByTypeCommand, IEnumerable<KeyValueCheckListViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetAllCheckListByTypeAndUaucReportIdHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public IEnumerable<KeyValueCheckListViewModel> Execute(GetAllCheckListByTypeCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueCheckListViewModel>> ExecuteAsync(GetAllCheckListByTypeCommand request)
        {
            var uaucReportCheckList = await unitOfWork.UAUCReportChecklistRepository
                .GetQuery().Where(x => x.UAUCReportId == request.UAUCReportId)
                .Select(x => new { x.ChecklistId, x.Remark }).ToListAsync();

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

            var checklistQuery = unitOfWork.MDCheckListRepository.GetQuery(false)
                .Where(c => c.Type == request.Type)
                .OrderBy(c => c.Name);

            var lstCheckListByEnterprise =
                await UaucReportCheckListHelper.GetCheckListByEnterprise(unitOfWork, _signInManager, checklistQuery,
                    mdEnterpriseId, false);

            var uaucReportCheckListId = uaucReportCheckList.Select(u => u.ChecklistId).ToList();

            var result = lstCheckListByEnterprise.Where(t => !t.ParentId.HasValue)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    RemarkOthersCheckList = uaucReportCheckList.Any(t => t.ChecklistId == x.Id) ? uaucReportCheckList.FirstOrDefault(y => y.ChecklistId == x.Id).Remark : string.Empty,
                    ParentCheckList = uaucReportCheckList.Any(t => t.ChecklistId == x.Id),
                    ChildCheckList = lstCheckListByEnterprise.Where(y => uaucReportCheckListId.Contains(y.Id))
                        .Where(y => y.IsActive).Select(y => y.Id),
                    KeyValueTreeNodeCheckListViewModels = lstCheckListByEnterprise
                        .Where(y => y.IsActive && y.ParentId == x.Id).Select(m =>
                            new
                            {
                                m.Id,
                                m.Name,
                                RemarkOthersCheckList = uaucReportCheckList.Any(t => t.ChecklistId == m.Id) ? uaucReportCheckList.FirstOrDefault(y => y.ChecklistId == m.Id).Remark : String.Empty,
                                ChildCheckList = lstCheckListByEnterprise.Where(t => uaucReportCheckListId.Contains(t.Id))
                                    .Where(t => t.IsActive).Select(t => t.Id),

                                KeyValueTreeNodeThreeCheckListViewModels = lstCheckListByEnterprise
                                    .Where(t => t.IsActive && t.ParentId == m.Id).Select(n =>
                                        new
                                        {
                                            n.Id,
                                            n.Name,
                                            RemarkOthersCheckList = uaucReportCheckList.Any(t => t.ChecklistId == n.Id) ? uaucReportCheckList.FirstOrDefault(y => y.ChecklistId == n.Id).Remark : String.Empty,
                                        })
                            })
                }).ToList();

            return result.Select(x => new KeyValueCheckListViewModel
            {
                IdGuid = x.Id,
                Name = x.Name,
                ParentCheckList = x.ParentCheckList,
                RemarkOthersCheckList = x.RemarkOthersCheckList,
                ChildCheckList = string.Join(",", x.ChildCheckList.ToArray()),
                Children = x.KeyValueTreeNodeCheckListViewModels.Select(t =>
                    new KeyValueTreeNodeCheckListViewModel
                    {
                        IdGuid = t.Id,
                        Name = t.Name,
                        RemarkOthersCheckList = t.RemarkOthersCheckList,
                        ChildCheckList = string.Join(",", t.ChildCheckList.ToArray()),
                        IsChecked = x.ChildCheckList.Contains(t.Id),
                        Children = t.KeyValueTreeNodeThreeCheckListViewModels.Select(m =>
                           new KeyValueTreeNodeThreeCheckListViewModel
                           {
                               IdGuid = m.Id,
                               Name = m.Name,
                               RemarkOthersCheckList = m.RemarkOthersCheckList,
                               IsChecked = t.ChildCheckList.Contains(m.Id)
                           }),
                    }),
                IsChecked = uaucReportCheckListId.Contains(x.Id)
            });
        }

        public bool IsParentChecked(Guid parentId, List<Guid> uaucReportCheckList, IEnumerable<Guid> selectedChilds,
            IEnumerable<object> childs)
        {
            if (childs.Any() && childs.Count() == selectedChilds.Count()
            ) // if all child selected , then parent selected
            {
                return true;
            }
            else if (uaucReportCheckList.Contains(parentId)) // if selected checklist contain parentId
            {
                return true;
            }

            return false;
        }
    }
}
