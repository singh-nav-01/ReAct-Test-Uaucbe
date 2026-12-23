namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddSuperiorLevel1forUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "SuperiorLevel1", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "SuperiorLevel1");
        }
    }
}
