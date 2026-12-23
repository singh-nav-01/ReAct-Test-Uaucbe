using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDTypeOfPerson;
using Petronas.Model.Entities.MasterData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfPerson
{
    public class UpdateMDTypeOfPersonHandler : BaseHandler, ICommandHandler<UpdateMDTypeOfPersonCommand, bool>
    {
        public UpdateMDTypeOfPersonHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateMDTypeOfPersonCommand request)
        {
            try
            {
                var entity = unitOfWork.MDTypeOfPersonRepository.GetQuery(true)
                    .FirstOrDefault(x => x.Id == request.Id);

                if (entity == null) return false;

                entity.TypeOfPerson = request.TypeOfPerson;
                entity.Description = request.Description;
                entity.IsActive = request.IsActive;

                unitOfWork.MDTypeOfPersonRepository.Update(entity);
                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
