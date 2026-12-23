namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdatemaxlengthforcolumnstatusinScheduletable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Schedule", "Status", c => c.String(maxLength: 20));
        }

        public override void Down()
        {
            AlterColumn("dbo.Schedule", "Status", c => c.String(maxLength: 10));
        }
    }
}
