namespace Petronas.Data.Migrations
{
    public partial class AddIsStaff2SummaryTable : DbMigrationBase
    {
        public override void Up()
        {
            AddColumn("summary.HazardCategory", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.HazardPotentialIncident", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.HazardPotentialIncidentSubcategory", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.Hazard", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.Manhour", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.NearRepeatDetails", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.NearRepeatParentChecklistDetails", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.NearRepeat", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.PotentialIncidentCategory", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.ZetoCategory", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.ZetoPotentialIncident", "IsStaff", c => c.Boolean(nullable: false));
            AddColumn("summary.Zeto", "IsStaff", c => c.Boolean(nullable: false));

            //// Exec SQL change store
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_CATEGORY.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY.sql");

            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_MANHOURS.sql");

            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT_DETAILS.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_NEARREPEAT_PARENTCHECKLIST_DETAILS.sql");

            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_POTENTIAL_INCIDENT_CATEGORY.sql");

            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO_CATEGORY.sql");
            //ExecuteSqlFiles(@"Migrations\Scripts\20220108_SP_SYNC_DATA_ZETO_POTENTIALINCIDENT.sql");

        }

        public override void Down()
        {
            DropColumn("summary.Zeto", "IsStaff");
            DropColumn("summary.ZetoPotentialIncident", "IsStaff");
            DropColumn("summary.ZetoCategory", "IsStaff");
            DropColumn("summary.PotentialIncidentCategory", "IsStaff");
            DropColumn("summary.NearRepeat", "IsStaff");
            DropColumn("summary.NearRepeatParentChecklistDetails", "IsStaff");
            DropColumn("summary.NearRepeatDetails", "IsStaff");
            DropColumn("summary.Manhour", "IsStaff");
            DropColumn("summary.Hazard", "IsStaff");
            DropColumn("summary.HazardPotentialIncidentSubcategory", "IsStaff");
            DropColumn("summary.HazardPotentialIncident", "IsStaff");
            DropColumn("summary.HazardCategory", "IsStaff");
        }
    }
}
