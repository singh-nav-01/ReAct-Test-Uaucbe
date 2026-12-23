namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddParentChecklist2UAUCReportChecklist : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReportChecklist", "ParentChecklistId", c => c.Guid());
            CreateIndex("dbo.UAUCReportChecklist", "ParentChecklistId");
            AddForeignKey("dbo.UAUCReportChecklist", "ParentChecklistId", "dbo.MDChecklist", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportChecklist", "ParentChecklistId", "dbo.MDChecklist");
            DropIndex("dbo.UAUCReportChecklist", new[] { "ParentChecklistId" });
            DropColumn("dbo.UAUCReportChecklist", "ParentChecklistId");
        }
    }
}
