namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSummaryManHourTable_RollbackAnalyticManHourtable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.Manhour",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Year = c.Int(nullable: false),
                    Month = c.Int(nullable: false),
                    OpuId = c.Guid(),
                    BuId = c.Guid(),
                    TotalUnsafeAct = c.Int(nullable: false),
                    TotalUnsafeCondition = c.Int(nullable: false),
                    TotalSafeAct = c.Int(nullable: false),
                    TotalManhour = c.Decimal(precision: 18, scale: 2),
                    UaPer1000Manhours = c.Decimal(precision: 18, scale: 2),
                    UcPer1000Manhours = c.Decimal(precision: 18, scale: 2),
                    SaPer1000Manhours = c.Decimal(precision: 18, scale: 2),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId);

            AddColumn("dbo.UAUCAnalyticManhours", "UaucCount", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "Manhours", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours", c => c.Single(nullable: false));
            DropColumn("dbo.UAUCAnalyticManhours", "ManHours1000");
            DropColumn("dbo.UAUCAnalyticManhours", "ReportCount");

            var path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);

            SqlFile(path + @"\Migrations\Scripts\20201213_SP_SYNC_DATA_MANHOURS.sql");
        }

        public override void Down()
        {
            AddColumn("dbo.UAUCAnalyticManhours", "ReportCount", c => c.Int(nullable: false));
            AddColumn("dbo.UAUCAnalyticManhours", "ManHours1000", c => c.Decimal(precision: 18, scale: 2));
            DropForeignKey("summary.Manhour", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.Manhour", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.Manhour", new[] { "BuId" });
            DropIndex("summary.Manhour", new[] { "OpuId" });
            DropColumn("dbo.UAUCAnalyticManhours", "UaucPer1000Manhours");
            DropColumn("dbo.UAUCAnalyticManhours", "Manhours");
            DropColumn("dbo.UAUCAnalyticManhours", "UaucCount");
            DropTable("summary.Manhour");
        }
    }
}
