namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddProgressToUserTemplateUploadHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserTemplateUploadHistories", "Progress", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UserTemplateUploadHistories", "Progress");
        }
    }
}
