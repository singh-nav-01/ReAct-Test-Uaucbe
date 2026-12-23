namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_table_SummaryHazardExtension_HazardCategoryExtension_SummaryHazardPotentialIncidentExtension : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "summary.HazardCategoryExtension",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Type = c.String(maxLength: 16),
                    Name = c.String(),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    LocationPdtId = c.Guid(),
                    OpuPdtId = c.Guid(),
                    BuPdtId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 512),
                    ChecklistId = c.Guid(),
                    ChecklistName = c.String(maxLength: 512),
                    IsStaff = c.Boolean(nullable: false),
                    ReportCount = c.Int(nullable: false),
                    SponsoringDepartmentId = c.Guid(),
                    SubDepartmentId = c.Guid(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDEnterprise", t => t.BuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDLocation", t => t.LocationPdtId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.SponsoringDepartmentId)
                .ForeignKey("dbo.MDLocation", t => t.SubDepartmentId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.LocationPdtId)
                .Index(t => t.OpuPdtId)
                .Index(t => t.BuPdtId)
                .Index(t => t.ParentChecklistId)
                .Index(t => t.ChecklistId)
                .Index(t => t.SponsoringDepartmentId)
                .Index(t => t.SubDepartmentId);

            CreateTable(
                "summary.HazardExtension",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    LocationPdtId = c.Guid(),
                    OpuPdtId = c.Guid(),
                    BuPdtId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    ChecklistId = c.Guid(),
                    ChecklistName = c.String(maxLength: 512),
                    ParentChecklistName = c.String(maxLength: 512),
                    HazardClassification = c.String(maxLength: 32),
                    IsStaff = c.Boolean(nullable: false),
                    ReportCount = c.Int(nullable: false),
                    SponsoringDepartmentId = c.Guid(),
                    SubDepartmentId = c.Guid(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDEnterprise", t => t.BuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDLocation", t => t.LocationPdtId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.SponsoringDepartmentId)
                .ForeignKey("dbo.MDLocation", t => t.SubDepartmentId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.LocationPdtId)
                .Index(t => t.OpuPdtId)
                .Index(t => t.BuPdtId)
                .Index(t => t.ParentChecklistId)
                .Index(t => t.ChecklistId)
                .Index(t => t.SponsoringDepartmentId)
                .Index(t => t.SubDepartmentId);

            CreateTable(
                "summary.HazardPotentialIncidentExtension",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    OpuId = c.Guid(nullable: false),
                    BuId = c.Guid(),
                    LocationPdtId = c.Guid(),
                    OpuPdtId = c.Guid(),
                    BuPdtId = c.Guid(),
                    ParentChecklistId = c.Guid(),
                    ParentChecklistName = c.String(maxLength: 512),
                    ChecklistId = c.Guid(),
                    ChecklistName = c.String(maxLength: 512),
                    IllnessInjury = c.Boolean(),
                    FireExplosion = c.Boolean(),
                    Lopc = c.Boolean(),
                    IsStaff = c.Boolean(nullable: false),
                    ReportCount = c.Int(nullable: false),
                    SponsoringDepartmentId = c.Guid(),
                    SubDepartmentId = c.Guid(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.MDEnterprise", t => t.BuId)
                .ForeignKey("dbo.MDEnterprise", t => t.BuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.LocationId)
                .ForeignKey("dbo.MDLocation", t => t.LocationPdtId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuId)
                .ForeignKey("dbo.MDEnterprise", t => t.OpuPdtId)
                .ForeignKey("dbo.MDChecklist", t => t.ParentChecklistId)
                .ForeignKey("dbo.MDLocation", t => t.SponsoringDepartmentId)
                .ForeignKey("dbo.MDLocation", t => t.SubDepartmentId)
                .Index(t => t.LocationId)
                .Index(t => t.OpuId)
                .Index(t => t.BuId)
                .Index(t => t.LocationPdtId)
                .Index(t => t.OpuPdtId)
                .Index(t => t.BuPdtId)
                .Index(t => t.ParentChecklistId)
                .Index(t => t.ChecklistId)
                .Index(t => t.SponsoringDepartmentId)
                .Index(t => t.SubDepartmentId);

        }

        public override void Down()
        {
            DropForeignKey("summary.HazardPotentialIncidentExtension", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "OpuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "LocationPdtId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "ChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "BuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardExtension", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardExtension", "OpuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardExtension", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardExtension", "LocationPdtId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "ChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardExtension", "BuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardExtension", "BuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategoryExtension", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "ParentChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardCategoryExtension", "OpuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategoryExtension", "OpuId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategoryExtension", "LocationPdtId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "LocationId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "ChecklistId", "dbo.MDChecklist");
            DropForeignKey("summary.HazardCategoryExtension", "BuPdtId", "dbo.MDEnterprise");
            DropForeignKey("summary.HazardCategoryExtension", "BuId", "dbo.MDEnterprise");
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "ChecklistId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "BuPdtId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "OpuPdtId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "LocationPdtId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "BuId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "OpuId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "LocationId" });
            DropIndex("summary.HazardExtension", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardExtension", new[] { "ChecklistId" });
            DropIndex("summary.HazardExtension", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardExtension", new[] { "BuPdtId" });
            DropIndex("summary.HazardExtension", new[] { "OpuPdtId" });
            DropIndex("summary.HazardExtension", new[] { "LocationPdtId" });
            DropIndex("summary.HazardExtension", new[] { "BuId" });
            DropIndex("summary.HazardExtension", new[] { "OpuId" });
            DropIndex("summary.HazardExtension", new[] { "LocationId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "ChecklistId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "ParentChecklistId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "BuPdtId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "OpuPdtId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "LocationPdtId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "BuId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "OpuId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "LocationId" });
            DropTable("summary.HazardPotentialIncidentExtension");
            DropTable("summary.HazardExtension");
            DropTable("summary.HazardCategoryExtension");
        }
    }
}
