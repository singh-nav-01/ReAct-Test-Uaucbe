namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddReporterIdMap2User : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCPotentialZetoEmail", "ReporterId", c => c.Guid());
            CreateIndex("dbo.UAUCPotentialZetoEmail", "ReporterId");
            AddForeignKey("dbo.UAUCPotentialZetoEmail", "ReporterId", "dbo.AspNetUsers", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCPotentialZetoEmail", "ReporterId", "dbo.AspNetUsers");
            DropIndex("dbo.UAUCPotentialZetoEmail", new[] { "ReporterId" });
            DropColumn("dbo.UAUCPotentialZetoEmail", "ReporterId");
        }
    }
}
