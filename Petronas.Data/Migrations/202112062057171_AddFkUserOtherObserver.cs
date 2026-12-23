namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddFkUserOtherObserver : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReportOtherObserver", "UserId");
            AddForeignKey("dbo.UAUCReportOtherObserver", "UserId", "dbo.AspNetUsers", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportOtherObserver", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCReportOtherObserver", new[] { "UserId" });
        }
    }
}
