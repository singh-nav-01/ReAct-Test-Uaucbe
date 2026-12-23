using Petronas.Model.Entities;
using System.Data.Entity;

namespace Petronas.Data
{
    public class StorageDbContext : DbContext
    {
        #region Constructor

        public StorageDbContext()
            : base("Name=StorageDbContext")
        {
        }

        #endregion

        #region Methods


        #endregion

        #region Accessors

        public DbSet<StorageAttachment> Attachments { get; set; }

        #endregion

        #region Methods

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            AddAttachmentTable(modelBuilder);

        }

        protected virtual void AddAttachmentTable(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StorageAttachment>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<StorageAttachment>()
                .HasIndex(x => x.IsDeleted);

            modelBuilder.Entity<StorageAttachment>()
                .ToTable("Attachments");


        }

        #endregion
    }
}