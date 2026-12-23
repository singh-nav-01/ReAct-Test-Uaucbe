using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfPerson
{
    public class GetMDTypeOfPersonByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDTypeOfPersonViewModel>
    {
        public GetMDTypeOfPersonByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<MDTypeOfPersonViewModel> ExecuteAsync(GetByIdCommand request)
        {
            try
            {
                var entity = await unitOfWork.MDTypeOfPersonRepository.GetQuery(request.IncludeInactive)
                    .FirstOrDefaultAsync(x => x.Id == request.Id);

                var result = new MDTypeOfPersonViewModel()
                {
                    Id = entity.Id,
                    TypeOfPerson = entity.TypeOfPerson,
                    Description = entity.Description,
                    IsActive = entity.IsActive
                };

                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }
}
