namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColumnsActivityPerformedByandNumberOfPeopleObservedtoUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "NumberOfPeopleObserved", c => c.Int());
            AddColumn("dbo.UAUCReport", "ActivityPerformedBy", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "ActivityPerformedBy");
            DropColumn("dbo.UAUCReport", "NumberOfPeopleObserved");
        }
    }
}
