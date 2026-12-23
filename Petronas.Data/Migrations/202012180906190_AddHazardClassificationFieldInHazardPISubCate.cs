namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddHazardClassificationFieldInHazardPISubCate : DbMigration
    {
        public override void Up()
        {
            AddColumn("summary.HazardPotentialIncidentSubcategory", "HazardClassification", c => c.String(maxLength: 50));

            var path = System.IO.Path.GetDirectoryName(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);
            SqlFile(path.Substring(6) + @"\Migrations\Scripts\20201217_SP_SYNC_DATA_HAZARD_POTENTIALINCIDENT_SUBCATEGORY.sql");
        }

        public override void Down()
        {
            DropColumn("summary.HazardPotentialIncidentSubcategory", "HazardClassification");
        }
    }
}
