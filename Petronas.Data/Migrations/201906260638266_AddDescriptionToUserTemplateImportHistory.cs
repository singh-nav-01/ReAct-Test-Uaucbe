namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddDescriptionToUserTemplateImportHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserTemplateUploadHistories", "Description", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UserTemplateUploadHistories", "Description");
        }
    }
}
