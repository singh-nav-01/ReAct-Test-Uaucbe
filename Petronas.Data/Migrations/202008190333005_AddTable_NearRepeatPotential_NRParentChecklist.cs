namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddTable_NearRepeatPotential_NRParentChecklist : DbMigration
    {
        public override void Up()
        {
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId);

            //var path = System.IO.Path.GetDirectoryName(
            //            System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            //var pathSyncDataNRParentChecklist = path.Substring(6) + @"\Migrations\Scripts\20200819_SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST.sql";
            //var pathSyncDataNRPotentialIncident = path.Substring(6) + @"\Migrations\Scripts\20200819_SP_SYNC_DATA_NEARREPEAT_POTENTIALINCIDENT.sql";

            //SqlFile(pathSyncDataNRParentChecklist);
            //SqlFile(pathSyncDataNRPotentialIncident);
        }

        public override void Down()
        {
            DropForeignKey("summary.NearRepeatPotentialIncident", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatPotentialIncident", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatPotentialIncident", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatParentChecklist", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatParentChecklist", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatParentChecklist", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklist", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "BuId" });
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "OpuId" });
            DropIndex("summary.NearRepeatPotentialIncident", new[] { "LocationId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "BuId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "OpuId" });
            DropIndex("summary.NearRepeatParentChecklist", new[] { "LocationId" });
            DropTable("summary.NearRepeatPotentialIncident");
            DropTable("summary.NearRepeatParentChecklist");
        }
    }
}
