namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangeMaxLengthCheckListName : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.MDChecklist", "Name", c => c.String(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.MDChecklist", "Name", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
