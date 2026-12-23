namespace Petronas.Data.Migrations
{
    public partial class AddOpuId2AnalyticSummaryTable : DbMigrationBase
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticRisk", "OpuId", c => c.Guid(nullable: false));
            AddColumn("dbo.UAUCAnalyticROC", "OpuId", c => c.Guid(nullable: false));
            AddColumn("dbo.UAUCAnalyticTS", "OpuId", c => c.Guid(nullable: false));

            //Sql(@"DECLARE @opuId UNIQUEIDENTIFIER;
            //    SET @opuId =
            //    (
            //        SELECT TOP 1 Id FROM [dbo].[MDEnterprise] WHERE EnterpriseParentId IS NULL
            //    );

            //    UPDATE UAUCAnalyticRisk
            //    SET OpuId = @opuId;

            //    UPDATE UAUCAnalyticROC
            //    SET OpuId = @opuId;

            //    UPDATE UAUCAnalyticTS
            //    SET OpuId = @opuId;");

            CreateIndex("dbo.UAUCAnalyticRisk", "OpuId");
            CreateIndex("dbo.UAUCAnalyticROC", "OpuId");
            CreateIndex("dbo.UAUCAnalyticTS", "OpuId");
            AddForeignKeyNoCheckConstraint("dbo.UAUCAnalyticRisk", "OpuId", "dbo.MDEnterprise", "Id");
            AddForeignKeyNoCheckConstraint("dbo.UAUCAnalyticROC", "OpuId", "dbo.MDEnterprise", "Id");
            AddForeignKeyNoCheckConstraint("dbo.UAUCAnalyticTS", "OpuId", "dbo.MDEnterprise", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCAnalyticTS", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCAnalyticROC", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCAnalyticRisk", "OpuId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCAnalyticTS", new[] { "OpuId" });
            DropIndex("dbo.UAUCAnalyticROC", new[] { "OpuId" });
            DropIndex("dbo.UAUCAnalyticRisk", new[] { "OpuId" });
            DropColumn("dbo.UAUCAnalyticTS", "OpuId");
            DropColumn("dbo.UAUCAnalyticROC", "OpuId");
            DropColumn("dbo.UAUCAnalyticRisk", "OpuId");
        }
    }
}
