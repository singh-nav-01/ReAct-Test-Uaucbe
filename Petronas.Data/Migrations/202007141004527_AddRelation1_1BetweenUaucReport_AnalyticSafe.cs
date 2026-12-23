namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddRelation1_1BetweenUaucReport_AnalyticSafe : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.UAUCAnalyticSafe", "Id");
            AddForeignKey("dbo.UAUCAnalyticSafe", "Id", "dbo.UAUCReport", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticSafe", "Id", "dbo.UAUCReport");
            DropIndex("dbo.UAUCAnalyticSafe", new[] { "Id" });
        }
    }
}
