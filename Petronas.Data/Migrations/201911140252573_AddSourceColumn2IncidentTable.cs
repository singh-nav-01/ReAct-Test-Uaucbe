namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSourceColumn2IncidentTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCIncident", "Source", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCIncident", "Source");
        }
    }
}
