namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangePin : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.String(maxLength: 10));
        }
    }
}
