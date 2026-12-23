namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeForeinKeyAnalaticProcessing : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCAnalyticPreprocessing", "Id");
            AddForeignKey("dbo.UAUCAnalyticPreprocessing", "Id", "dbo.UAUCReport", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticPreprocessing", "Id", "dbo.UAUCReport");
            DropIndex("dbo.UAUCAnalyticPreprocessing", new[] { "Id" });
        }
    }
}
