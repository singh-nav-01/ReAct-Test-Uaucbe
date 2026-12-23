using System;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDCheckList;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Domain.ViewModel.MasterData.CheckList;

namespace Petronas.Domain.Handlers.MasterData.MDCheckList
{
    public class GetAllCheckListByEnterpriseIdHandler : BaseHandler, ICommandHandler<GetAllCheckListByEnterpriseIdCommand, List<CheckListTreeNodeViewModel>>
    {
        public GetAllCheckListByEnterpriseIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        { 
        }

        public async Task<List<CheckListTreeNodeViewModel>> ExecuteAsync(GetAllCheckListByEnterpriseIdCommand request)
        {
            var checklist = unitOfWork.MDCheckListRepository.GetQuery()
                                                        .Where(x => x.NewMdEnterpriseId == request.EnterpriseId && x.Type == request.ObservationType)
                                                        .ToList();
            var mainChecklist = checklist.Where(x => !x.ParentId.HasValue).OrderBy(x => x.Name).ToList();
            var result = new List<CheckListTreeNodeViewModel>();
            foreach (var mdCheckList in mainChecklist)
            {
                var item = new CheckListTreeNodeViewModel
                {
                    Id = mdCheckList.Id,
                    Name = mdCheckList.Name,
                    Title = mdCheckList.Name
                };
                item.Children = GetChildCheckList(checklist, mdCheckList.Id);
                result.Add(item);
            }

            return result;
        }

        private List<CheckListTreeNodeViewModel> GetChildCheckList(List<Model.Entities.MDCheckList> checkLists, Guid checklistId)
        {
            var childItems = checkLists.Where(x => x.ParentId == checklistId)
                                        .OrderBy(x => x.Name)
                                        .Select(x => new CheckListTreeNodeViewModel
                                        {
                                                            Id = x.Id,
                                                            Name = x.Name,
                                                            Title = x.Name
                                        })
                                        .ToList();
            return childItems;
        }
    }
}
