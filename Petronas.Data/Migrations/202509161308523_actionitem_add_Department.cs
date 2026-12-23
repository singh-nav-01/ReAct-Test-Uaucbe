namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class actionitem_add_Department : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActionItemOtherActionParty", "DepartmentId", c => c.Guid());
            AddColumn("dbo.ActionVerifiers", "DepartmentId", c => c.Guid());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ActionVerifiers", "DepartmentId");
            DropColumn("dbo.ActionItemOtherActionParty", "DepartmentId");
        }
    }
}
