namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeROCTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UAUCAnalyticROC", "MDEnterpriseId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCAnalyticROC", new[] { "MDEnterpriseId" });
            AddColumn("dbo.UAUCAnalyticROC", "UAUCDailyClosedReport", c => c.Int());
            AddColumn("dbo.UAUCAnalyticROC", "UAUCWeeklyClosedReport", c => c.Int());
            AddColumn("dbo.UAUCAnalyticROC", "IsActionTaken", c => c.Boolean(nullable: false));
            AddColumn("dbo.UAUCAnalyticROC", "InsertedDateDaily", c => c.DateTime());
            AddColumn("dbo.UAUCAnalyticROC", "PercentageClosedDaily", c => c.Single());
            AddColumn("dbo.UAUCAnalyticROC", "PercentageClosedWeekly", c => c.Single());
            DropColumn("dbo.UAUCAnalyticROC", "MDEnterpriseId");
            DropColumn("dbo.UAUCAnalyticROC", "UcCount");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticROC", "UcCount", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticROC", "MDEnterpriseId", c => c.Guid());
            DropColumn("dbo.UAUCAnalyticROC", "PercentageClosedWeekly");
            DropColumn("dbo.UAUCAnalyticROC", "PercentageClosedDaily");
            DropColumn("dbo.UAUCAnalyticROC", "InsertedDateDaily");
            DropColumn("dbo.UAUCAnalyticROC", "IsActionTaken");
            DropColumn("dbo.UAUCAnalyticROC", "UAUCWeeklyClosedReport");
            DropColumn("dbo.UAUCAnalyticROC", "UAUCDailyClosedReport");
            CreateIndex("dbo.UAUCAnalyticROC", "MDEnterpriseId");
            AddForeignKey("dbo.UAUCAnalyticROC", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
        }
    }
}
