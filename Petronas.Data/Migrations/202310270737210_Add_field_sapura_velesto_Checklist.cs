namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_field_sapura_velesto_Checklist : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDChecklist", "SapuraEnergyCategory", c => c.String());
            AddColumn("dbo.MDChecklist", "VelestoCategory", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.MDChecklist", "VelestoCategory");
            DropColumn("dbo.MDChecklist", "SapuraEnergyCategory");
        }
    }
}
