namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddTableNRObservation : DbMigration
    {
        public override void Up()
        {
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.ParentChecklistId);

            //var path = System.IO.Path.GetDirectoryName(
            //           System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            //path = path.Substring(6);
            //SqlFile(path + @"\Migrations\Scripts\20200819_SP_SYNC_DATA_NEARREPEAT_OBSERVATION.sql");
        }

        public override void Down()
        {
            DropForeignKey("summary.NearRepeatObservation", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.NearRepeatObservation", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.NearRepeatObservation", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatObservation", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.NearRepeatObservation", new[] { "ParentChecklistId" });
            DropIndex("summary.NearRepeatObservation", new[] { "BuId" });
            DropIndex("summary.NearRepeatObservation", new[] { "OpuId" });
            DropIndex("summary.NearRepeatObservation", new[] { "LocationId" });
            DropTable("summary.NearRepeatObservation");
        }
    }
}
