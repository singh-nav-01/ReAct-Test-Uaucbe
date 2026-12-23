namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddHazardPotentialIncident_ZetoPotentialIncident : DbMigration
    {
        public override void Up()
        {
            DropIndex("summary.Hazard", new[] { "OpuId" });
            DropIndex("summary.Zeto", new[] { "OpuId" });
            CreateTable(
                "summary.HazardPotentialIncident",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 255),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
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
                "summary.ZetoPotentialIncident",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ZetoId = c.Guid(),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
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

            AddColumn("summary.Hazard", "ParentChecklistId", c => c.Guid());
            AlterColumn("summary.Hazard", "OpuId", c => c.Guid(nullable: false));
            AlterColumn("summary.Zeto", "OpuId", c => c.Guid(nullable: false));
            CreateIndex("summary.Hazard", "OpuId");
            CreateIndex("summary.Hazard", "ParentChecklistId");
            CreateIndex("summary.Zeto", "OpuId");
            CreateIndex("summary.Zeto", "ZetoId");
            AddForeignKey("summary.Hazard", "ParentChecklistId", "dbo.MDChecklist", "Id");
            AddForeignKey("summary.Zeto", "ZetoId", "dbo.UAUCAnalyticZeto", "Id");
            DropColumn("summary.Hazard", "ParentChecklistName");
            DropColumn("summary.Zeto", "ParentChecklistName");
            DropColumn("summary.Zeto", "ZetoDescription");


            var path = System.IO.Path.GetDirectoryName(
                       System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);

            SqlFile(path + @"\Migrations\Scripts\20200820_SP_SYNC_DATA_ZETO.sql");
            SqlFile(path + @"\Migrations\Scripts\20200820_SP_SYNC_DATA_ZETO_POTENTIALINCIDENT.sql");
        }

        public override void Down()
        {
            AddColumn("summary.Zeto", "ZetoDescription", c => c.String(maxLength: 255));
            AddColumn("summary.Zeto", "ParentChecklistName", c => c.String(maxLength: 255));
            AddColumn("summary.Hazard", "ParentChecklistName", c => c.String(maxLength: 255));
            DropForeignKey("summary.Zeto", "ZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("summary.ZetoPotentialIncident", "ZetoId", "dbo.UAUCAnalyticZeto");
            DropForeignKey("summary.ZetoPotentialIncident", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.ZetoPotentialIncident", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoPotentialIncident", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.Hazard", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardPotentialIncident", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardPotentialIncident", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardPotentialIncident", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncident", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.Zeto", new[] { "ZetoId" });
            DropIndex("summary.Zeto", new[] { "OpuId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "ZetoId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "BuId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "OpuId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "LocationId" });
            DropIndex("summary.Hazard", new[] { "ParentChecklistId" });
            DropIndex("summary.Hazard", new[] { "OpuId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "BuId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "OpuId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "LocationId" });
            AlterColumn("summary.Zeto", "OpuId", c => c.Guid());
            AlterColumn("summary.Hazard", "OpuId", c => c.Guid());
            DropColumn("summary.Hazard", "ParentChecklistId");
            DropTable("summary.ZetoPotentialIncident");
            DropTable("summary.HazardPotentialIncident");
            CreateIndex("summary.Zeto", "OpuId");
            CreateIndex("summary.Hazard", "OpuId");
        }
    }
}
