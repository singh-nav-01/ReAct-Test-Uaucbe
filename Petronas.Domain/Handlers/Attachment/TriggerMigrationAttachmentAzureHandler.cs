using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class TriggerMigrationAttachmentAzureHandler : BaseHandler, ICommandHandler<TriggerMigrationAttachmentAzureCommand, int>
    {

        private readonly IStorageUnitOfWork _storageUnitOfWork;
        public TriggerMigrationAttachmentAzureHandler(IStorageUnitOfWork storageUnitOfWork, IPetronasHistoryTrackingUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _storageUnitOfWork = storageUnitOfWork;
        }

        public async Task<int> ExecuteAsync(TriggerMigrationAttachmentAzureCommand request)
        {
            int takeitem = 10;

            var lstAttachments = _storageUnitOfWork.AttachmentRepository.GetQuery()
                .Where(c => c.IsAzureBlob != true && c.ContentFile != null)
                .OrderByDescending(a => a.InsertedAt);

            var total = lstAttachments.Count();

            var count = total;

            while (count > 0)
            {
                var lstitem = lstAttachments.Take(takeitem).ToList();
                if (lstitem.Any())
                {
                    foreach (var attachment in lstitem)
                    {
                        await BlobStorageHelper.CreateStorageBlobAsync(attachment.ReferenceId, attachment.Id, attachment.ContentFile);

                        attachment.IsAzureBlob = true;
                        //attachment.ContentFile = null;
                        _storageUnitOfWork.AttachmentRepository.Update(attachment);
                    }

                    _storageUnitOfWork.SaveChanges();

                    count = count - takeitem;
                }
            }

            return total;
        }
    }
}
