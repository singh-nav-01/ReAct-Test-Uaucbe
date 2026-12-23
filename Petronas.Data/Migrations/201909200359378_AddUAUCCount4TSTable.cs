namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddUAUCCount4TSTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCAnalyticTS", "UAUCCount", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCAnalyticTS", "UAUCCount");
        }
    }
}
