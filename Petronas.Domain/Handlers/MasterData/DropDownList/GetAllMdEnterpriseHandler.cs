using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.DropDownList;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.DropDownList
{
    public class GetAllMdEnterpriseHandler : BaseHandler, ICommandHandler<GetAllMdEnterpriseCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetAllMdEnterpriseHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllMdEnterpriseCommand request)
        {
            var result = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(e => new KeyValueViewModel
                {
                    IdGuid = e.Id,
                    Name = e.Name
                })
                .ToListAsync();

            return result;
        }
    }
}
