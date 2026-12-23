namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_AiscObservationSource_UaucReport_Table : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "AiscObservationSource", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "AiscObservationSource");
        }
    }
}
