namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeLengthPCLNameSummaryTable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("summary.HazardCategory", "ParentChecklistName", c => c.String(maxLength: 512));
            AlterColumn("summary.HazardPotentialIncident", "ParentChecklistName", c => c.String(maxLength: 512));
            AlterColumn("summary.HazardPotentialIncidentSubcategory", "ParentChecklistName", c => c.String(maxLength: 512));
            AlterColumn("summary.Hazard", "ParentChecklistName", c => c.String(maxLength: 512));

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200818_SP_SYNC_DATA_NEARREPEAT.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200820_SP_SYNC_DATA_ZETO.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200820_SP_SYNC_DATA_ZETO_POTENTIALINCIDENT.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200909_SP_SYNC_DATA_HAZARD.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200909_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_HAZARD_CATEGORY.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200916_SP_SYNC_DATA_ZETO_CATEGORY.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200917_SP_UPDATE_ACTIVITY_NAMES.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20200917_SP_UPDATE_PARENT_CHECKLIST_NAMES.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201106_SP_SYNC_DATA_NEARREPEAT_DETAILS.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201106_SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201213_SP_SYNC_DATA_MANHOURS.sql");
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201217_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY.sql");

        }

        public override void Down()
        {
            AlterColumn("summary.Hazard", "ParentChecklistName", c => c.String(maxLength: 255));
            AlterColumn("summary.HazardPotentialIncidentSubcategory", "ParentChecklistName", c => c.String(maxLength: 255));
            AlterColumn("summary.HazardPotentialIncident", "ParentChecklistName", c => c.String(maxLength: 255));
            AlterColumn("summary.HazardCategory", "ParentChecklistName", c => c.String(maxLength: 255));
        }
    }
}
