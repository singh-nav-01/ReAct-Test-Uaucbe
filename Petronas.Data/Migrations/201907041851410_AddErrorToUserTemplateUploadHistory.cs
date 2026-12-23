namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddErrorToUserTemplateUploadHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserTemplateUploadHistories", "Error", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UserTemplateUploadHistories", "Error");
        }
    }
}
