namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddColorForSWACategory : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDSWACategory", "ColorCode", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.MDSWACategory", "ColorCode");
        }
    }
}
