using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllActionTypeHandler : BaseHandler, ICommandHandler<GetAllActionTypeCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetAllActionTypeHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public IEnumerable<KeyValueViewModel> Execute(GetAllActionTypeCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllActionTypeCommand request)
        {
            var ids = unitOfWork.EnumerationRepository.GetQuery(true)
                .Where(c => c.Name.Equals(Constant.Enumeration.ActionType)).Select(c => c.Id);

            var q = unitOfWork.EnumerationItemRepository.GetQuery(true)
                .Where(c => ids.Contains(c.EnumerationId));

            var result = await q.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).ToListAsync();

            return result;
        }
    }
}