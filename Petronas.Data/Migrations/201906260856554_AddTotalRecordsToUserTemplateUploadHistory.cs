namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddTotalRecordsToUserTemplateUploadHistory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UserTemplateUploadHistories", "TotalRecords", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UserTemplateUploadHistories", "TotalRecords");
        }
    }
}
