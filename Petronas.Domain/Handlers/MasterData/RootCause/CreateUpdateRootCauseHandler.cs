using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.RootCause
{
    public class CreateUpdateRootCauseHandler : BaseHandler, ICommandHandler<RootCauseModel, bool>
    {
        public CreateUpdateRootCauseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public bool Execute(RootCauseModel request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RootCauseModel request)
        {
            if (request.Id == Guid.Empty)
            {
                if (!IsExistsRootCause(request.Name))
                {
                    var entity = new Model.Entities.RootCause
                    {
                        Id = request.Id,
                        Name = request.Name,
                        IsActive = request.IsActive,
                        Description = request.Description,
                        IsDeleted = false,
                    };
                    unitOfWork.RootCauseRepository.Add(entity);
                }
                else
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "The RootCause Name already exists.");
                }
            }
            else
            {
                if (!IsExistsRootCause(request.Name, request.Id))
                {
                    var data = await unitOfWork.RootCauseRepository
               .GetQuery(true)
               .FirstOrDefaultAsync(x => x.Id == request.Id);
                    if (data != null)
                    {
                        data.Name = request.Name;
                        data.IsActive = request.IsActive;
                        data.Description = request.Description;
                        data.IsDeleted = false;
                        unitOfWork.RootCauseRepository.Update(data);
                    }
                }
                else
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "The RootCause Name already exists.");
                }
            }
            await unitOfWork.SaveChangesAsync();
            return true;
        }

        private bool IsExistsRootCause(string name, Guid? id = null)
        {
            if (id == null || id == Guid.Empty)
            {
                return unitOfWork.RootCauseRepository.GetQuery(true).Any(x => x.Name.Equals(name));
            }
            else
            {
                return unitOfWork.RootCauseRepository.GetQuery(true).Any(x => x.Name.Equals(name) && x.Id != id);
            }

        }
    }
}
