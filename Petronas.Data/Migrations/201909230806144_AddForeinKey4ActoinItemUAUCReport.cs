namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddForeinKey4ActoinItemUAUCReport : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.ActionItem", "UAUCReportId");
            //AddForeignKey("dbo.ActionItem", "UAUCReportId", "dbo.UAUCReport", "Id");
            Sql(@"ALTER TABLE [dbo].[ActionItem]  WITH NOCHECK ADD  CONSTRAINT [FK_dbo.ActionItem_dbo.UAUCReport_UAUCReportId] FOREIGN KEY([UAUCReportId])
                REFERENCES[dbo].[UAUCReport]([Id])");
        }

        public override void Down()
        {
            DropForeignKey("dbo.ActionItem", "UAUCReportId", "dbo.UAUCReport");
            DropIndex("dbo.ActionItem", new[] { "UAUCReportId" });
        }
    }
}
