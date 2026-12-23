namespace Petronas.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrgaTables : DbMigrationBase
    {
        public override void Up()
        {
            CreateTable(
                "orga.Company",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Oid = c.String(maxLength: 16),
                        Name = c.String(maxLength: 255),
                        Description = c.String(maxLength: 512),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "orga.EmployeeBasic",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Oid = c.String(maxLength: 16),
                        Title = c.String(maxLength: 255),
                        FirstName = c.String(maxLength: 128),
                        LastName = c.String(maxLength: 128),
                        MiddleName = c.String(maxLength: 128),
                        FullName = c.String(maxLength: 255),
                        ADUsername = c.String(maxLength: 255),
                        Email = c.String(maxLength: 255),
                        CompanyId = c.String(maxLength: 16),
                        CompanyOid = c.String(maxLength: 16),
                        CompanyName = c.String(maxLength: 255),
                        OrgUnitId = c.String(maxLength: 16),
                        OrgUnitOid = c.String(maxLength: 16),
                        OrgUnitName = c.String(maxLength: 255),
                        SuperiorId = c.String(maxLength: 16),
                        SuperiorOid = c.String(maxLength: 16),
                        SuperiorName = c.String(maxLength: 255),
                        DivisionCode = c.String(maxLength: 16),
                        DepartmentCode = c.String(maxLength: 16),
                        PositionOid = c.String(maxLength: 16),
                        PositionName = c.String(maxLength: 255),
                        PhoneNo = c.String(maxLength: 64),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "orga.OrganizationUnit",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Oid = c.String(maxLength: 16),
                        Name = c.String(maxLength: 255),
                        Description = c.String(maxLength: 512),
                        Attributes = c.String(maxLength: 64),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
        }
        
        public override void Down()
        {
            DropTable("orga.OrganizationUnit");
            DropTable("orga.EmployeeBasic");
            DropTable("orga.Company");
        }
    }
}
