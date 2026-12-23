namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class AddCompanyOid2Summary : DbMigrationBase
    {
        public override void Up()
        {
            DropForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategoryExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation");
            DropIndex("summary.HazardCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardCategoryExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentExtension", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.Hazard", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeat", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.Zeto", new[] { "SponsoringDepartmentId" });
            AddColumn("summary.HazardCategory", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.HazardCategoryExtension", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.HazardExtension", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.HazardPotentialIncidentExtension", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.HazardPotentialIncident", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.HazardPotentialIncidentSubcategory", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.Hazard", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.NearRepeatDetails", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.NearRepeatParentChecklistDetails", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.NearRepeat", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.PotentialIncidentCategory", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.ZetoCategory", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.ZetoPotentialIncident", "CompanyOid", c => c.String(maxLength: 4));
            AddColumn("summary.Zeto", "CompanyOid", c => c.String(maxLength: 4));
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String(maxLength: 4));
            AlterColumn("orga.Company", "Oid", c => c.String(maxLength: 4));
            AlterColumn("orga.EmployeeBasic", "CompanyOid", c => c.String(maxLength: 4));
            DropColumn("summary.HazardCategory", "SponsoringDepartmentId");
            DropColumn("summary.HazardCategoryExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            DropColumn("summary.Hazard", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatDetails", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeat", "SponsoringDepartmentId");
            DropColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            DropColumn("summary.ZetoCategory", "SponsoringDepartmentId");
            DropColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.Zeto", "SponsoringDepartmentId");
        }

        public override void Down()
        {
            AddColumn("summary.Zeto", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeat", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.Hazard", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardCategoryExtension", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardCategory", "SponsoringDepartmentId", c => c.Guid());
            AlterColumn("orga.EmployeeBasic", "CompanyOid", c => c.String(maxLength: 16));
            AlterColumn("orga.Company", "Oid", c => c.String(maxLength: 16));
            AlterColumn("dbo.UAUCReport", "CompanyOid", c => c.String(maxLength: 64));
            DropColumn("summary.Zeto", "CompanyOid");
            DropColumn("summary.ZetoPotentialIncident", "CompanyOid");
            DropColumn("summary.ZetoCategory", "CompanyOid");
            DropColumn("summary.PotentialIncidentCategory", "CompanyOid");
            DropColumn("summary.NearRepeat", "CompanyOid");
            DropColumn("summary.NearRepeatParentChecklistDetails", "CompanyOid");
            DropColumn("summary.NearRepeatDetails", "CompanyOid");
            DropColumn("summary.Hazard", "CompanyOid");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "CompanyOid");
            DropColumn("summary.HazardPotentialIncident", "CompanyOid");
            DropColumn("summary.HazardPotentialIncidentExtension", "CompanyOid");
            DropColumn("summary.HazardExtension", "CompanyOid");
            DropColumn("summary.HazardCategoryExtension", "CompanyOid");
            DropColumn("summary.HazardCategory", "CompanyOid");
            CreateIndex("summary.Zeto", "SponsoringDepartmentId");
            CreateIndex("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            CreateIndex("summary.ZetoCategory", "SponsoringDepartmentId");
            CreateIndex("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeat", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            CreateIndex("summary.NearRepeatDetails", "SponsoringDepartmentId");
            CreateIndex("summary.Hazard", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            CreateIndex("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardCategoryExtension", "SponsoringDepartmentId");
            CreateIndex("summary.HazardCategory", "SponsoringDepartmentId");
            AddForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardCategoryExtension", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
        }
    }
}
