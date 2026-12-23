namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColumnColorCodeForTableMDEnterprise : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDEnterprise", "ColorCode", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.MDEnterprise", "ColorCode");
        }
    }
}
