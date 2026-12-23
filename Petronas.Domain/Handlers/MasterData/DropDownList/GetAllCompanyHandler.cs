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
    public class GetAllCompanyHandler : BaseHandler, ICommandHandler<GetAllCompanyCommand, IEnumerable<KeyValueViewModel>>
    {
        public GetAllCompanyHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<IEnumerable<KeyValueViewModel>> ExecuteAsync(GetAllCompanyCommand request)
        {
            var result = await unitOfWork.OracleCompanyRepository.GetQuery()
                .Select(e => new KeyValueViewModel
                {
                    Id = e.Oid,
                    Name = e.Name
                })
                .OrderBy(d => d.Name)
                .ToListAsync();

            return result;
        }
    }
}
