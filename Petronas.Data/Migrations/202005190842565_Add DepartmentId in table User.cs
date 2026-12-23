namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddDepartmentIdintableUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "DepartmentId", c => c.Guid());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "DepartmentId");
        }
    }
}
