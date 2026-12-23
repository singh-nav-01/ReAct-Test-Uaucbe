namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class FixMigrationHistory : DbMigration
    {
        public override void Up()
        {
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsMarkedAsRead");
            DropColumn("dbo.UAUCReport", "IsMarkedAsDelete");
        }
    }
}
