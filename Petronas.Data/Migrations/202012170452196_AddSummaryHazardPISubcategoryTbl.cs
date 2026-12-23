namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSummaryHazardPISubcategoryTbl : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.HazardPotentialIncidentSubcategory",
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
                    LopcCategory = c.String(),
                    FireCategory = c.String(),
                    FireCauses = c.String(),
                    LopcSubcategories = c.String(),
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
            //            System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            //SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201217_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY.sql");

        }

        public override void Down()
        {
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "BuId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "OpuId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "LocationId" });
            DropTable("summary.HazardPotentialIncidentSubcategory");
        }
    }
}
