namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddNearRepeatDetails : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.NearRepeatDetails",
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
        }

        public override void Down()
        {
            DropForeignKey("summary.NearRepeatDetails", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatDetails", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatDetails", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatDetails", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.NearRepeatDetails", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatDetails", new[] { "BuId" });
            DropIndex("summary.NearRepeatDetails", new[] { "OpuId" });
            DropIndex("summary.NearRepeatDetails", new[] { "LocationId" });
            DropTable("summary.NearRepeatDetails");
        }
    }
}
