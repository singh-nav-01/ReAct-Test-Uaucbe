namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_Field_AiscObservationSource_HazardPotentialIncidentExtension : DbMigration
    {
        public override void Up()
        {
            AddColumn("summary.HazardPotentialIncidentExtension", "AiscObservationSource", c => c.String());
        }

        public override void Down()
        {
            DropColumn("summary.HazardPotentialIncidentExtension", "AiscObservationSource");
        }
    }
}
