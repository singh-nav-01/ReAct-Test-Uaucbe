namespace Petronas.Data.Migrations
{

    public partial class AddIsStaff2Report : DbMigrationBase
    {
        public override void Up()
        {
            AddColumn("dbo.UAUCReport", "IsStaff", c => c.Boolean(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.UAUCReport", "IsStaff");
        }
    }
}
