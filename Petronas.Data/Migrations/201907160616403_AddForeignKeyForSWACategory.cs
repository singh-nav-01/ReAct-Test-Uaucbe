namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeignKeyForSWACategory : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReport", "MDSWACategoryId");
            AddForeignKey("dbo.UAUCReport", "MDSWACategoryId", "dbo.MDSWACategory", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReport", "MDSWACategoryId", "dbo.MDSWACategory");
            DropIndex("dbo.UAUCReport", new[] { "MDSWACategoryId" });
        }
    }
}
