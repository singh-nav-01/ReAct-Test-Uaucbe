namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSummaryHazardZetoNearRepeat : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.Hazard",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(),
                    BuId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 255),
                    HazardClassification = c.String(maxLength: 32),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId);

            CreateTable(
                "summary.NearRepeat",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    IsUnsafeAct = c.Boolean(nullable: false),
                    IsUnsafeCondition = c.Boolean(nullable: false),
                    IsSafeAct = c.Boolean(nullable: false),
                    Duplicate = c.Byte(),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId);

            CreateTable(
                "summary.Zeto",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(),
                    BuId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 255),
                    ZetoId = c.Guid(),
                    ZetoDescription = c.String(maxLength: 255),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId);

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6) + @"\Migrations\Scripts\20200818_SP_SYNC_DATA_NEARREPEAT.sql";
            SqlFile(path);
        }

        public override void Down()
        {
            DropForeignKey("summary.Zeto", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.Zeto", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.Zeto", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeat", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeat", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeat", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.Hazard", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.Hazard", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.Hazard", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.Zeto", new[] { "BuId" });
            DropIndex("summary.Zeto", new[] { "OpuId" });
            DropIndex("summary.Zeto", new[] { "LocationId" });
            DropIndex("summary.NearRepeat", new[] { "BuId" });
            DropIndex("summary.NearRepeat", new[] { "OpuId" });
            DropIndex("summary.NearRepeat", new[] { "LocationId" });
            DropIndex("summary.Hazard", new[] { "BuId" });
            DropIndex("summary.Hazard", new[] { "OpuId" });
            DropIndex("summary.Hazard", new[] { "LocationId" });
            DropTable("summary.Zeto");
            DropTable("summary.NearRepeat");
            DropTable("summary.Hazard");
        }
    }
}
