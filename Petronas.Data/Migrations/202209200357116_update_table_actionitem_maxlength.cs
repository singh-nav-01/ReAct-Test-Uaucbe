namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class update_table_actionitem_maxlength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ActionItem", "ActionDescription", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.ActionItem", "ActionDescription", c => c.String(maxLength: 100));
        }
    }
}
