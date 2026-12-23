using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllPriorityHandler : BaseHandler, ICommandHandler<GetAllPriorityCommand, IEnumerable<PriorityViewModel>>
    {
        public GetAllPriorityHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public IEnumerable<PriorityViewModel> Execute(GetAllPriorityCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<PriorityViewModel>> ExecuteAsync(GetAllPriorityCommand request)
        {
            var q = unitOfWork.PriorityRepository.GetQuery();

            var result = q
                 .Select(m => new PriorityViewModel
                 {
                     Id = m.Id,
                     Name = m.Name,
                     Description = m.Description,
                     DurationCategory = m.DurationCategory,
                     Duration = m.Duration,
                     IsActive = m.IsActive,
                     UpdatedAt = m.UpdatedAt
                 });

            result = result.OrderBy(o => o.Duration);
            return result.ToList();
        }
    }
}