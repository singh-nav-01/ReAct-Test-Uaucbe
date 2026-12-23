namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemoveReporterId : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "ReporterId", "dbo.UAUCReport");
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "ReporterId" });
            DropColumn("dbo.UAUCPotentialZetoEmail", "ReporterId");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCPotentialZetoEmail", "ReporterId", c => c.Guid());
            CreateIndex("dbo.UAUCPotentialZetoEmail", "ReporterId");
            AddForeignKey("dbo.UAUCPotentialZetoEmail", "ReporterId", "dbo.UAUCReport", "Id");
        }
    }
}
