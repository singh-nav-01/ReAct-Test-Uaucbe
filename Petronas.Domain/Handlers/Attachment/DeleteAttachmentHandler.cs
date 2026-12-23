using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Attachment;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class DeleteAttachmentHandler : ICommandHandler<DeleteAttachmentCommand, Guid>
    {
        #region Properties

        private readonly IApplicationSignInManager _signInManager;

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        #endregion

        #region Constructor

        public DeleteAttachmentHandler(IStorageUnitOfWork unitOfWork, IApplicationSignInManager signInManager)
        {
            _signInManager = signInManager;
            _storageUnitOfWork = unitOfWork;
        }

        #endregion

        #region Methods

        public async Task<Guid> ExecuteAsync(DeleteAttachmentCommand request)
        {
            var entity = await _storageUnitOfWork.AttachmentRepository.GetByIdAsync(request.Id);
            _storageUnitOfWork.AttachmentRepository.Delete(entity);
            await _storageUnitOfWork.SaveChangesAsync();

            return entity.Id;
        }

        #endregion
    }
}
