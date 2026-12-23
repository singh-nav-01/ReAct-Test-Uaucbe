namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateUAUCAnalyticManHours : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation");
            DropIndex("dbo.UAUCAnalyticManhours", new[] { "LocationId" });
            RenameColumn(table: "dbo.UAUCAnalyticManhours", name: "EnterpriseId", newName: "OpuId");
            RenameIndex(table: "dbo.UAUCAnalyticManhours", name: "IX_EnterpriseId", newName: "IX_OpuId");
            AddColumn("dbo.UAUCAnalyticManhours", "ManHours1000", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.UAUCAnalyticManhours", "ReportCount", c => c.Int(nullable: false));
            DropColumn("dbo.UAUCAnalyticManhours", "LocationId");
            DropColumn("dbo.UAUCAnalyticManhours", "UaucCount");
            DropColumn("dbo.UAUCAnalyticManhours", "Manhours");
            DropColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours");

            //var path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            //path = path.Substring(6);

            //SqlFile(path + @"\Migrations\Scripts\20200918_SP_SYNC_DATA_ANALYTIC_MANHOURS.sql");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours", c => c.Single(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "Manhours", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "UaucCount", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "LocationId", c => c.Guid());
            DropColumn("dbo.UAUCAnalyticManhours", "ReportCount");
            DropColumn("dbo.UAUCAnalyticManhours", "ManHours1000");
            RenameIndex(table: "dbo.UAUCAnalyticManhours", name: "IX_OpuId", newName: "IX_EnterpriseId");
            RenameColumn(table: "dbo.UAUCAnalyticManhours", name: "OpuId", newName: "EnterpriseId");
            CreateIndex("dbo.UAUCAnalyticManhours", "LocationId");
            AddForeignKey("dbo.UAUCAnalyticManhours", "LocationId", "dbo.MDLocation", "Id");
        }
    }
}
