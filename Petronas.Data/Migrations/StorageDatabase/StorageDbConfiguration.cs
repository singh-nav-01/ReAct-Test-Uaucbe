namespace Petronas.Data.Migrations.StorageDatabase
{
    using System.Data.Entity.Migrations;

    internal sealed class StorageDbConfiguration : DbMigrationsConfiguration<StorageDbContext>
    {
        public StorageDbConfiguration()
        {
            AutomaticMigrationsEnabled = false;
            MigrationsDirectory = @"Migrations\StorageDatabase";
        }

        protected override void Seed(StorageDbContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data.
        }
    }
}
