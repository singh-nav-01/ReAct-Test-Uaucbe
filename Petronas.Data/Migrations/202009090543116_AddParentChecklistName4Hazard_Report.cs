namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddParentChecklistName4Hazard_Report : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "ParentChecklistNames", c => c.String());
            AddColumn("summary.Hazard", "ParentChecklistName", c => c.String(maxLength: 255));

            var path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            path = path.Substring(6);

            SqlFile(path + @"\Migrations\Scripts\20200909_SP_SYNC_DATA_HAZARD.sql");
            SqlFile(path + @"\Migrations\Scripts\20200909_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT.sql");
            SqlFile(path + @"\Migrations\Scripts\20200917_SP_UPDATE_PARENT_CHECKLIST_NAMES.sql");
        }

        public override void Down()
        {
            DropColumn("summary.Hazard", "ParentChecklistName");
            DropColumn("dbo.UAUCReport", "ParentChecklistNames");
        }
    }
}
