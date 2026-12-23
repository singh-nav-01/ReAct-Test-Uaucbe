namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ChangedatatypeforPininApplicationUsermodel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.String(maxLength: 10));
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.Int());
        }
    }
}
