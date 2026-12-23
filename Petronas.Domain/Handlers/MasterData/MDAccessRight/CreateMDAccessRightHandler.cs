using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDAccessRight
{
    public class CreateMDAccessRightHandler : BaseHandler, ICommandHandler<CreateMDAccessRightCommand, MDAccessRightViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public CreateMDAccessRightHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager)
            : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<MDAccessRightViewModel> ExecuteAsync(CreateMDAccessRightCommand request)
        {
            var isExsited = await unitOfWork.MDAccessRightRepository.GetQuery()
                                            .AnyAsync(x => request.Name == x.Name);

            if (isExsited)
                throw new ArgumentException(Constant.ErrorFromServer + "The AccessRight name already exists. Please try again!");

            //Create MDAccessRight
            var mdAccessRight = new Model.Entities.MasterData.MDAccessRight
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Sequence = request.Sequence,
                Category = request.Category,
                Description = request.Description,
                IsActive = true,
            };

            unitOfWork.MDAccessRightRepository.Add(mdAccessRight);
            await unitOfWork.SaveChangesAsync();
            return new MDAccessRightViewModel { Id = mdAccessRight.Id };
        }
    }
}
