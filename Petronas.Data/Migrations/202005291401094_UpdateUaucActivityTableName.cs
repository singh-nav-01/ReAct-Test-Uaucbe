namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateUaucActivityTableName : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.UAUCReportActivity", newName: "UAUCReportActivities");
        }

        public override void Down()
        {
            RenameTable(name: "dbo.UAUCReportActivities", newName: "UAUCReportActivity");
        }
    }
}
