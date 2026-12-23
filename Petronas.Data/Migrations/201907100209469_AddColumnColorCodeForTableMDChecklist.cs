namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColumnColorCodeForTableMDChecklist : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDChecklist", "ColorCode", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.MDChecklist", "ColorCode");
        }
    }
}
