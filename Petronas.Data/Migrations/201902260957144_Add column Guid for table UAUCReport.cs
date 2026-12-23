namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnGuidfortableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "EndorserUserId", c => c.Guid());
            AddColumn("dbo.UAUCReportOtherEndorser", "UserId", c => c.Guid(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReportOtherEndorser", "UserId");
            DropColumn("dbo.UAUCReport", "EndorserUserId");
        }
    }
}
