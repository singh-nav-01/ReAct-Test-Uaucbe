namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddObDate2AlalaticTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalytic", "ObservationDateTime", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalytic", "ObservationDateTime");
        }
    }
}
