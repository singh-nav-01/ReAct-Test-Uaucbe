namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class update_MDQrCode_v1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MDQrCode", "OpuId", c => c.Guid(nullable: false));
            AddColumn("dbo.MDQrCode", "Remarks", c => c.String());
            AddColumn("dbo.MDQrCode", "ContactPerson1Name", c => c.String());
            AddColumn("dbo.MDQrCode", "ContactPerson1Number", c => c.String());
            AddColumn("dbo.MDQrCode", "ContactPerson2Name", c => c.String());
            AddColumn("dbo.MDQrCode", "ContactPerson2Number", c => c.String());
            AddColumn("dbo.MDQrCode", "SetTemplateIn", c => c.String());
            DropColumn("dbo.MDQrCode", "EnterpriseId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.MDQrCode", "EnterpriseId", c => c.Guid(nullable: false));
            DropColumn("dbo.MDQrCode", "SetTemplateIn");
            DropColumn("dbo.MDQrCode", "ContactPerson2Number");
            DropColumn("dbo.MDQrCode", "ContactPerson2Name");
            DropColumn("dbo.MDQrCode", "ContactPerson1Number");
            DropColumn("dbo.MDQrCode", "ContactPerson1Name");
            DropColumn("dbo.MDQrCode", "Remarks");
            DropColumn("dbo.MDQrCode", "OpuId");
        }
    }
}
