namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSummaryNearRepeatChecklistDetailsTbl : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("summary.NearRepeatDetails", "ParentChecklistId", "dbo.MDChecklist");
            DropIndex("summary.NearRepeatDetails", new[] { "ParentChecklistId" });
            CreateTable(
                "summary.NearRepeatParentChecklistDetails",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    IsUnsafeAct = c.Boolean(nullable: false),
                    IsUnsafeCondition = c.Boolean(nullable: false),
                    IsSafeAct = c.Boolean(nullable: false),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    Observation = c.String(),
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

            AddColumn("summary.NearRepeatDetails", "ParentChecklistIds", c => c.String());
            AddColumn("summary.NearRepeatDetails", "ParentChecklistNames", c => c.String());
            DropColumn("summary.NearRepeatDetails", "ParentChecklistId");

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            var pathSyncDataNRDetails = path.Substring(6) + @"\Migrations\Scripts\20201106_SP_SYNC_DATA_NEARREPEAT_DETAILS.sql";
            var pathSyncDataNRPChecklistDetails = path.Substring(6) + @"\Migrations\Scripts\20201106_SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS.sql";
            SqlFile(pathSyncDataNRDetails);
            SqlFile(pathSyncDataNRPChecklistDetails);
        }

        public override void Down()
        {
            AddColumn("summary.NearRepeatDetails", "ParentChecklistId", c => c.Guid());
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "BuId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "OpuId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "LocationId" });
            DropColumn("summary.NearRepeatDetails", "ParentChecklistNames");
            DropColumn("summary.NearRepeatDetails", "ParentChecklistIds");
            DropTable("summary.NearRepeatParentChecklistDetails");
            CreateIndex("summary.NearRepeatDetails", "ParentChecklistId");
            AddForeignKey("summary.NearRepeatDetails", "ParentChecklistId", "dbo.MDChecklist", "Id");
        }
    }
}
