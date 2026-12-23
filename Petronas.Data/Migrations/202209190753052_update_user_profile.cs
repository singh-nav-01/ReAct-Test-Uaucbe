namespace Petronas.Data.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class update_user_profile : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "SubDepartmentId", c => c.Guid());
            CreateIndex("dbo.AspNetUsers", "SubDepartmentId");
            AddForeignKey("dbo.AspNetUsers", "SubDepartmentId", "dbo.MDLocation", "Id");
        }

        public override void Down()
        {
            DropForeignKey("dbo.AspNetUsers", "SubDepartmentId", "dbo.MDLocation");
            DropIndex("dbo.AspNetUsers", new[] { "SubDepartmentId" });
            DropColumn("dbo.AspNetUsers", "SubDepartmentId");
        }
    }
}
