namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Remove3TableSummaryNearRepeat : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("summary.NearRepeatObservation", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatObservation", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatObservation", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatObservation", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatParentChecklist", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatParentChecklist", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklist", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatParentChecklist", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatPotentialIncident", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatPotentialIncident", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatPotentialIncident", "OpuId", "dbo.MDEnterprise");
            DropIndex("summary.NearRepeatObservation", new[] { "LocationId" });
            DropIndex("summary.NearRepeatObservation", new[] { "OpuId" });
            DropIndex("summary.NearRepeatObservation", new[] { "BuId" });
            DropIndex("summary.NearRepeatObservation", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "LocationId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "OpuId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "BuId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "LocationId" });
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "OpuId" });
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "BuId" });
            DropTable("summary.NearRepeatObservation");
            DropTable("summary.NearRepeatParentChecklist");
            DropTable("summary.NearRepeatPotentialIncident");
        }

        public override void Down()
        {
            CreateTable(
                "summary.NearRepeatPotentialIncident",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    Duplicate = c.Byte(),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "summary.NearRepeatParentChecklist",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    Duplicate = c.Byte(),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "summary.NearRepeatObservation",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    Observation = c.String(),
                    Duplicate = c.Byte(),
                    ReportCount = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id);

            CreateIndex("summary.NearRepeatPotentialIncident", "BuId");
            CreateIndex("summary.NearRepeatPotentialIncident", "OpuId");
            CreateIndex("summary.NearRepeatPotentialIncident", "LocationId");
            CreateIndex("summary.NearRepeatParentChecklist", "ParentChecklistId");
            CreateIndex("summary.NearRepeatParentChecklist", "BuId");
            CreateIndex("summary.NearRepeatParentChecklist", "OpuId");
            CreateIndex("summary.NearRepeatParentChecklist", "LocationId");
            CreateIndex("summary.NearRepeatObservation", "ParentChecklistId");
            CreateIndex("summary.NearRepeatObservation", "BuId");
            CreateIndex("summary.NearRepeatObservation", "OpuId");
            CreateIndex("summary.NearRepeatObservation", "LocationId");
            AddForeignKey("summary.NearRepeatPotentialIncident", "OpuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("summary.NearRepeatPotentialIncident", "LocationId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatPotentialIncident", "BuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("summary.NearRepeatParentChecklist", "ParentChecklistId", "dbo.MDChecklist", "Id");
            AddForeignKey("summary.NearRepeatParentChecklist", "OpuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("summary.NearRepeatParentChecklist", "LocationId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatParentChecklist", "BuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("summary.NearRepeatObservation", "ParentChecklistId", "dbo.MDChecklist", "Id");
            AddForeignKey("summary.NearRepeatObservation", "OpuId", "dbo.MDEnterprise", "Id");
            AddForeignKey("summary.NearRepeatObservation", "LocationId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatObservation", "BuId", "dbo.MDEnterprise", "Id");
        }
    }
}
