namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddTemplateImportUploadHistoryTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ImportTemplateUploadHistories", "InsertedById", "dbo.AspNetUsers");
        }

        public override void Down()
        {
            AddForeignKey("dbo.ImportTemplateUploadHistories", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
