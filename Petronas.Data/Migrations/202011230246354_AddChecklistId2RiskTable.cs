namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddChecklistId2RiskTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticRisk", "ChecklistId", c => c.Guid());
            CreateIndex("dbo.UAUCAnalyticRisk", "ChecklistId");
            AddForeignKey("dbo.UAUCAnalyticRisk", "ChecklistId", "dbo.MDChecklist", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticRisk", "ChecklistId", "dbo.MDChecklist");
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "ChecklistId" });
            DropColumn("dbo.UAUCAnalyticRisk", "ChecklistId");
        }
    }
}
