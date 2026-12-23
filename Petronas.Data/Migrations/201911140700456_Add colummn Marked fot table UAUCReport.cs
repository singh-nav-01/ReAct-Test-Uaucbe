namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddcolummnMarkedfottableUAUCReport : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsMarkedAsDelete", c => c.Boolean());
            AddColumn("dbo.UAUCReport", "IsMarkedAsRead", c => c.Boolean());
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsMarkedAsRead");
            DropColumn("dbo.UAUCReport", "IsMarkedAsDelete");
        }
    }
}
