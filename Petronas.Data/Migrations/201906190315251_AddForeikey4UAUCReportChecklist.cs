namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeikey4UAUCReportChecklist : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCReportChecklist", "ChecklistId");
            AddForeignKey("dbo.UAUCReportChecklist", "ChecklistId", "dbo.MDChecklist", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportChecklist", "ChecklistId", "dbo.MDChecklist");
            DropIndex("dbo.UAUCReportChecklist", new[] { "ChecklistId" });
        }
    }
}
