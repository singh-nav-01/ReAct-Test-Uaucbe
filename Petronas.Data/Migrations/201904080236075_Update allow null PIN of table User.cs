namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class UpdateallownullPINoftableUser : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.Int());
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "Pin", c => c.Int(nullable: false));
        }
    }
}
