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
    public class GetAllActionCompletionStatusHandler : BaseHandler, ICommandHandler<GetAllActionCompletionStatusCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetAllActionCompletionStatusHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public IEnumerable<KeyValueViewModel> Execute(GetAllActionCompletionStatusCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllActionCompletionStatusCommand request)
        {
            var ids = unitOfWork.EnumerationRepository.GetQuery(true)
                .Where(c => c.Name.Equals(Constant.Enumeration.UAUCActionCompletionStatus)).Select(c => c.Id);

            var q = unitOfWork.EnumerationItemRepository.GetQuery(true)
                .Where(c => ids.Contains(c.EnumerationId) && c.IsActive);

            var result = await q.Select(e => new KeyValueViewModel
            {
                IdGuid = e.Id,
                Name = e.Name
            }).ToListAsync();

            return result;
        }
    }
}