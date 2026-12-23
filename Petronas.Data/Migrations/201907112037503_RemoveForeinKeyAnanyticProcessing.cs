namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemoveForeinKeyAnanyticProcessing : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UAUCAnalyticPreprocessing", "UAUCReportId", "dbo.UAUCReport");
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "UAUCReportId" });
            DropColumn("dbo.UAUCAnalyticPreprocessing", "UAUCReportId");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticPreprocessing", "UAUCReportId", c => c.Guid(nullable: false));
            CreateIndex("dbo.UAUCAnalyticPreprocessing", "UAUCReportId");
            AddForeignKey("dbo.UAUCAnalyticPreprocessing", "UAUCReportId", "dbo.UAUCReport", "Id");
        }
    }
}
