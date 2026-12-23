namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class addimintegrationfields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "LocationImId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "IncidentId", c => c.Guid());
            AddColumn("dbo.UAUCReport", "IncidentNo", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IncidentNo");
            DropColumn("dbo.UAUCReport", "IncidentId");
            DropColumn("dbo.UAUCReport", "LocationImId");
        }
    }
}
