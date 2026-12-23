using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfEmergencyResponse
{
    public class CreateTypeOfEmergencyResponseHandler : BaseHandler, ICommandHandler<CreateTypeOfEmergencyResponseCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public CreateTypeOfEmergencyResponseHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(CreateTypeOfEmergencyResponseCommand request)
        {
            var exists = await unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery(true).AnyAsync(x => x.Name == request.Name);

            if (exists)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "TheType Of Emergency Response Field already exists.");
            }

            var entity = new Model.Entities.MDTypeOfEmergencyResponse
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = request.IsActive,
            };

            unitOfWork.MDTypeOfEmergencyResponseRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
