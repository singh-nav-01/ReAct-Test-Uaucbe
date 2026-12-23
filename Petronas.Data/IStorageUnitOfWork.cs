using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System.Threading.Tasks;

namespace Petronas.Data
{
    public interface IStorageUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Repository to access to attachments.
        /// </summary>
        StorageRepository<StorageAttachment> AttachmentRepository { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Save changes into database.
        /// </summary>
        /// <returns></returns>
        int SaveChanges();

        /// <summary>
        /// Save changes into database asynchronously.
        /// </summary>
        /// <returns></returns>
        Task<int> SaveChangesAsync();

        #endregion

    }
}