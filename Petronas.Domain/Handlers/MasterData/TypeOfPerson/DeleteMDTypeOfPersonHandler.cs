using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDTypeOfPerson;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfPerson
{
    public class DeleteMDTypeOfPersonHandler : BaseHandler, ICommandHandler<DeleteMDTypeOfPersonCommand, bool>
    {
        public DeleteMDTypeOfPersonHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public bool Execute(DeleteMDTypeOfPersonCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteMDTypeOfPersonCommand request)
        {
            var entity = unitOfWork.MDTypeOfPersonRepository.GetQuery(true).FirstOrDefault(i => i.Id == request.Id);

            if (entity != null)
            {
                entity.IsDeleted = true;
                unitOfWork.MDTypeOfPersonRepository.Update(entity);
                await unitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}
