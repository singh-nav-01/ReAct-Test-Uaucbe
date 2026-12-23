namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolumnReporterIdfortableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "ReporterId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "ReporterId");
        }
    }
}
