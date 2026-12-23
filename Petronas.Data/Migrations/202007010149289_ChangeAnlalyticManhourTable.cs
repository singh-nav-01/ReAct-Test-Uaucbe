namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeAnlalyticManhourTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation");
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "LocationId" });
            AddColumn("dbo.UAUCAnalyticManhours", "Year", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "EnterpriseId", c => c.Guid());
            AddColumn("dbo.UAUCAnalyticManhours", "BuId", c => c.Guid());
            AddColumn("dbo.UAUCAnalyticManhours", "HazardClassification", c => c.String());
            AddColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours", c => c.Single(nullable: false));
            CreateIndex("dbo.UAUCAnalyticManhours", "EnterpriseId");
            CreateIndex("dbo.UAUCAnalyticManhours", "BuId");
            AddForeignKey("dbo.UAUCAnalyticManhours", "BuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("dbo.UAUCAnalyticManhours", "EnterpriseId", "dbo.MDEnterprise", "Id");
            DropColumn("dbo.UAUCAnalyticManhours", "LocationId");
            DropColumn("dbo.UAUCAnalyticManhours", "ManhoursPerDay");
            DropColumn("dbo.UAUCAnalyticManhours", "Numberofworkers");
            DropColumn("dbo.UAUCAnalyticManhours", "UaucStaffRatiobyMonth");
            DropColumn("dbo.UAUCAnalyticManhours", "RemainingUauc");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticManhours", "RemainingUauc", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "UaucStaffRatiobyMonth", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "Numberofworkers", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "ManhoursPerDay", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "LocationId", c => c.Guid());
            DropForeignKey("dbo.UAUCAnalyticManhours", "EnterpriseId", "dbo.MDEnterprise");
            DropForeignKey("dbo.UAUCAnalyticManhours", "BuId", "dbo.MDEnterprise");
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "BuId" });
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "EnterpriseId" });
            DropColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours");
            DropColumn("dbo.UAUCAnalyticManhours", "HazardClassification");
            DropColumn("dbo.UAUCAnalyticManhours", "BuId");
            DropColumn("dbo.UAUCAnalyticManhours", "EnterpriseId");
            DropColumn("dbo.UAUCAnalyticManhours", "Year");
            CreateIndex("dbo.UAUCAnalyticManhours", "LocationId");
            AddForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation", "Id");
        }
    }
}
