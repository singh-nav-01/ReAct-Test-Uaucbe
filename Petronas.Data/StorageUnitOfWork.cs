using Petronas.Data.Infrastructure;
using Petronas.Model.Entities;
using System.Threading.Tasks;

namespace Petronas.Data
{
    public class StorageUnitOfWork : IStorageUnitOfWork
    {
        #region Constructor

        public StorageUnitOfWork(StorageDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        #endregion

        #region Accessors

        /// <summary>
        ///     Attachment orm.
        /// </summary>
        public StorageRepository<StorageAttachment> AttachmentRepository =>
            _attachmentRepository ?? (_attachmentRepository = new StorageRepository<StorageAttachment>(_dbContext));

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <returns></returns>
        public virtual int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }

        /// <summary>
        /// <inheritdoc />
        /// </summary>
        /// <returns></returns>
        public virtual Task<int> SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }

        #endregion

        #region Properties

        private readonly StorageDbContext _dbContext;

        private StorageRepository<StorageAttachment> _attachmentRepository;

        #endregion
    }
}