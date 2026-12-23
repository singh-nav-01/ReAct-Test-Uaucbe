namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddFieldDepartmentNsubDepartmentForTableWPrefixSummaryExceptManhour : DbMigration
    {
        public override void Up()
        {
            AddColumn("summary.HazardCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardCategory", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncident", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.HazardPotentialIncidentSubcategory", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.Hazard", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.Hazard", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatDetails", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeatParentChecklistDetails", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeat", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.NearRepeat", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.PotentialIncidentCategory", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoCategory", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoCategory", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.ZetoPotentialIncident", "SubDepartmentId", c => c.Guid());
            AddColumn("summary.Zeto", "SponsoringDepartmentId", c => c.Guid());
            AddColumn("summary.Zeto", "SubDepartmentId", c => c.Guid());
            //CreateIndex("summary.HazardCategory", "SponsoringDepartmentId");
            //CreateIndex("summary.HazardCategory", "SubDepartmentId");
            //CreateIndex("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            //CreateIndex("summary.HazardPotentialIncident", "SubDepartmentId");
            //CreateIndex("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            //CreateIndex("summary.HazardPotentialIncidentSubcategory", "SubDepartmentId");
            //CreateIndex("summary.Hazard", "SponsoringDepartmentId");
            //CreateIndex("summary.Hazard", "SubDepartmentId");
            //CreateIndex("summary.NearRepeatDetails", "SponsoringDepartmentId");
            //CreateIndex("summary.NearRepeatDetails", "SubDepartmentId");
            //CreateIndex("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            //CreateIndex("summary.NearRepeatParentChecklistDetails", "SubDepartmentId");
            //CreateIndex("summary.NearRepeat", "SponsoringDepartmentId");
            //CreateIndex("summary.NearRepeat", "SubDepartmentId");
            //CreateIndex("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            //CreateIndex("summary.PotentialIncidentCategory", "SubDepartmentId");
            //CreateIndex("summary.ZetoCategory", "SponsoringDepartmentId");
            //CreateIndex("summary.ZetoCategory", "SubDepartmentId");
            //CreateIndex("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            //CreateIndex("summary.ZetoPotentialIncident", "SubDepartmentId");
            //CreateIndex("summary.Zeto", "SponsoringDepartmentId");
            //CreateIndex("summary.Zeto", "SubDepartmentId");
            AddForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardCategory", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncident", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.HazardPotentialIncidentSubcategory", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Hazard", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatDetails", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeatParentChecklistDetails", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.NearRepeat", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.PotentialIncidentCategory", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoCategory", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.ZetoPotentialIncident", "SubDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation", "Id");
            AddForeignKey("summary.Zeto", "SubDepartmentId", "dbo.MDLocation", "Id");
        }

        public override void Down()
        {
            DropForeignKey("summary.Zeto", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Zeto", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoPotentialIncident", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoCategory", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.ZetoCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.PotentialIncidentCategory", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.PotentialIncidentCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeat", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeat", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatDetails", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.NearRepeatDetails", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Hazard", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.Hazard", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncident", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardPotentialIncident", "SponsoringDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategory", "SubDepartmentId", "dbo.MDLocation");
            DropForeignKey("summary.HazardCategory", "SponsoringDepartmentId", "dbo.MDLocation");
            DropIndex("summary.Zeto", new[] { "SubDepartmentId" });
            DropIndex("summary.Zeto", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "SubDepartmentId" });
            DropIndex("summary.ZetoPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.ZetoCategory", new[] { "SubDepartmentId" });
            DropIndex("summary.ZetoCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "SubDepartmentId" });
            DropIndex("summary.PotentialIncidentCategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeat", new[] { "SubDepartmentId" });
            DropIndex("summary.NearRepeat", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "SubDepartmentId" });
            DropIndex("summary.NearRepeatParentChecklistDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.NearRepeatDetails", new[] { "SubDepartmentId" });
            DropIndex("summary.NearRepeatDetails", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.Hazard", new[] { "SubDepartmentId" });
            DropIndex("summary.Hazard", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardPotentialIncidentSubcategory", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardPotentialIncident", new[] { "SponsoringDepartmentId" });
            DropIndex("summary.HazardCategory", new[] { "SubDepartmentId" });
            DropIndex("summary.HazardCategory", new[] { "SponsoringDepartmentId" });
            DropColumn("summary.Zeto", "SubDepartmentId");
            DropColumn("summary.Zeto", "SponsoringDepartmentId");
            DropColumn("summary.ZetoPotentialIncident", "SubDepartmentId");
            DropColumn("summary.ZetoPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.ZetoCategory", "SubDepartmentId");
            DropColumn("summary.ZetoCategory", "SponsoringDepartmentId");
            DropColumn("summary.PotentialIncidentCategory", "SubDepartmentId");
            DropColumn("summary.PotentialIncidentCategory", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeat", "SubDepartmentId");
            DropColumn("summary.NearRepeat", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatParentChecklistDetails", "SubDepartmentId");
            DropColumn("summary.NearRepeatParentChecklistDetails", "SponsoringDepartmentId");
            DropColumn("summary.NearRepeatDetails", "SubDepartmentId");
            DropColumn("summary.NearRepeatDetails", "SponsoringDepartmentId");
            DropColumn("summary.Hazard", "SubDepartmentId");
            DropColumn("summary.Hazard", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "SubDepartmentId");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "SponsoringDepartmentId");
            DropColumn("summary.HazardPotentialIncident", "SubDepartmentId");
            DropColumn("summary.HazardPotentialIncident", "SponsoringDepartmentId");
            DropColumn("summary.HazardCategory", "SubDepartmentId");
            DropColumn("summary.HazardCategory", "SponsoringDepartmentId");
        }
    }
}
