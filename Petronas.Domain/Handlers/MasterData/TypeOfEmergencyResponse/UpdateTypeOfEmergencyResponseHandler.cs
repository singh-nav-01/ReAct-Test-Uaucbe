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
    public class UpdateTypeOfEmergencyResponseHandler : BaseHandler, ICommandHandler<UpdateTypeOfEmergencyResponseCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public UpdateTypeOfEmergencyResponseHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<bool> ExecuteAsync(UpdateTypeOfEmergencyResponseCommand request)
        {
            var exists = await unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery(true)
                            .AnyAsync(x => x.Id != request.Id && x.Name == request.Name);

            if (exists)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "TheType Of Emergency Response Field already exists.");
            }

            var data = await unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery(true)
                        .FirstOrDefaultAsync(x => x.Id == request.Id);

            if (data != null)
            {
                data.Name = request.Name;
                data.Description = request.Description;
                data.IsActive = request.IsActive;
            }

            unitOfWork.MDTypeOfEmergencyResponseRepository.Update(data);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
