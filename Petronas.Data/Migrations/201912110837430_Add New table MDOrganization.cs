namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class AddNewtableMDOrganization : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDOrganization",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(nullable: false),
                    OrganizationStatus = c.String(nullable: false),
                    Code = c.String(),
                    Type = c.String(),
                    ShortName = c.String(),
                    Description = c.String(),
                    RegistrationNumber = c.String(),
                    RegistrationDate = c.DateTime(),
                    ContactNumber = c.String(),
                    FaxNumber = c.String(),
                    Url = c.String(),
                    OrganizationType = c.String(),
                    MDEnterpriseId = c.Guid(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDOrganization_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.MDOrganization", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDOrganization", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDOrganization", new[] { "UpdatedById" });
            DropIndex("dbo.MDOrganization", new[] { "InsertedById" });
            DropIndex("dbo.MDOrganization", new[] { "IsDeleted" });
            DropTable("dbo.MDOrganization",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDOrganization_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
