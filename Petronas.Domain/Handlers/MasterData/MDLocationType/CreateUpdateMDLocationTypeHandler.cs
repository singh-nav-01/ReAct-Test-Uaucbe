using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDLocationType;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocationType
{
    public class CreateUpdateMDLocationTypeHandler : BaseHandler, ICommandHandler<CreateUpdateMDLocationTypeCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public CreateUpdateMDLocationTypeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public bool Execute(CreateUpdateMDLocationTypeCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateUpdateMDLocationTypeCommand request)
        {
            if (request.IsEdit)
            {
                var result = await UpdateMdLocationType(request);
                return result;
            }
            else
            {
                var result = await CreateMdLocationType(request);
                return result;
            }
        }

        private async Task<bool> CreateMdLocationType(CreateUpdateMDLocationTypeCommand request)
        {
            var repository = unitOfWork.MDLocationTypeRepository;
            // validate
            var exist = await repository.GetQuery(true).AnyAsync(x => x.Name == request.Name);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "The Location Type Name already exists.");
            }

            var entity = new Model.Entities.MDLocationType
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                IsActive = true,
            };

            repository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<bool> UpdateMdLocationType(CreateUpdateMDLocationTypeCommand request)
        {
            var id = request.Id;
            var repository = unitOfWork.MDLocationTypeRepository;

            var entity = await repository.GetQuery(true).SingleOrDefaultAsync(i => i.Id == id);

            if (entity == null)
                return false;  //no entity found

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.IsActive = request.IsActive;

            repository.Update(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
