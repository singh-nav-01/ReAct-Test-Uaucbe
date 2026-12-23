namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColumnMDEnterpriseIdfortableImportTemplateUploadHistories : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ImportTemplateUploadHistories", "MDEnterpriseId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.ImportTemplateUploadHistories", "MDEnterpriseId");
        }
    }
}
