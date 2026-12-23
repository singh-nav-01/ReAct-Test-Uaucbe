using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDTypeOfPerson;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfPerson
{
    public class CreateMDTypeOfPersonHandler : BaseHandler, ICommandHandler<CreateMDTypeOfPersonCommand, bool>
    {
        public CreateMDTypeOfPersonHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public bool Execute(CreateMDTypeOfPersonCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateMDTypeOfPersonCommand request)
        {
            var isExist = await unitOfWork.MDTypeOfPersonRepository.GetQuery(true)
                .AnyAsync(x => x.TypeOfPerson.Equals(request.TypeOfPerson, StringComparison.InvariantCultureIgnoreCase));

            if (isExist) return false;

            var newTypeOfPerson = new MDTypeOfPerson()
            {
                Id = Guid.NewGuid(),
                Description = request.Description,
                TypeOfPerson = request.TypeOfPerson,
                IsActive = request.IsActive
            };

            unitOfWork.MDTypeOfPersonRepository.Add(newTypeOfPerson);
            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
