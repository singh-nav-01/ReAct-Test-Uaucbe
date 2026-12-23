namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSummaryCategory3Table : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.HazardCategory",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Type = c.String(maxLength: 16),
                    Name = c.String(),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 255),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.ParentChecklistId);

            CreateTable(
                "summary.PotentialIncidentCategory",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Type = c.String(maxLength: 16),
                    Name = c.String(),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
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
                "summary.ZetoCategory",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Type = c.String(maxLength: 16),
                    Name = c.String(),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ZetoId = c.Guid(nullable: false),
                    ZetoDescription = c.String(),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.UAUCAnalyticZeto", t => t.ZetoId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.ZetoId);

            var path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);

            SqlFile(path + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY.sql");
            SqlFile(path + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_HAZARD_CATEGORY.sql");
            SqlFile(path + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_ZETO_CATEGORY.sql");
        }

        public override void Down()
        {
            DropForeignKey("summary.ZetoCategory", "ZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("summary.ZetoCategory", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.ZetoCategory", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoCategory", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.PotentialIncidentCategory", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.PotentialIncidentCategory", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.PotentialIncidentCategory", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategory", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardCategory", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategory", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategory", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.ZetoCategory", new[] { "ZetoId" });
            DropIndex("summary.ZetoCategory", new[] { "BuId" });
            DropIndex("summary.ZetoCategory", new[] { "OpuId" });
            DropIndex("summary.ZetoCategory", new[] { "LocationId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "BuId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "OpuId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "LocationId" });
            DropIndex("summary.HazardCategory", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardCategory", new[] { "BuId" });
            DropIndex("summary.HazardCategory", new[] { "OpuId" });
            DropIndex("summary.HazardCategory", new[] { "LocationId" });
            DropTable("summary.ZetoCategory");
            DropTable("summary.PotentialIncidentCategory");
            DropTable("summary.HazardCategory");
        }
    }
}
