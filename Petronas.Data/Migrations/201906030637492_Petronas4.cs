namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Petronas4 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDChecklist", "TypeLevel", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.MDChecklist", "TypeLevel");
        }
    }
}
