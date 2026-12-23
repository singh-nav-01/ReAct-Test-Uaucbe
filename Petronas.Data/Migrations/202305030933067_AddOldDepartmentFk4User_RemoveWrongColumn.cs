namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOldDepartmentFk4User_RemoveWrongColumn : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.AspNetUsers", "DepartmentId");
            AddForeignKey("dbo.AspNetUsers", "DepartmentId", "dbo.MDLocation", "Id");

            // MDEnterprise_Id
            DropForeignKey("dbo.MDLocation", "MDEnterprise_Id", "dbo.MDEnterprise");
            DropIndex("dbo.MDLocation", new[] { "MDEnterprise_Id" });
            DropColumn("dbo.MDLocation", "MDEnterprise_Id");

            // MDEnterpriseId
            AddForeignKey("dbo.MDLocation", "MDEnterpriseId", "dbo.MDEnterprise", "Id");
            CreateIndex("dbo.MDLocation", "MDEnterpriseId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUsers", "DepartmentId", "dbo.MDLocation");
            DropIndex("dbo.AspNetUsers", new[] { "DepartmentId" });

            // MDEnterprise_Id
            AddColumn("dbo.MDLocation", "MDEnterprise_Id", c => c.Guid());
            CreateIndex("dbo.MDLocation", "MDEnterprise_Id");
            AddForeignKey("dbo.MDLocation", "MDEnterprise_Id", "dbo.MDEnterprise", "Id");

            // MDEnterpriseId
            DropForeignKey("dbo.MDLocation", "MDEnterpriseId", "dbo.MDEnterprise");
            DropIndex("dbo.MDLocation", new[] { "MDEnterpriseId" });
        }
    }
}
