namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class add_MDQrCode : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDQrCode",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        EnterpriseId = c.Guid(nullable: false),
                        LocationId = c.Guid(nullable: false),
                        Url = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDQrCode_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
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
            DropForeignKey("dbo.MDQrCode", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDQrCode", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDQrCode", new[] { "UpdatedById" });
            DropIndex("dbo.MDQrCode", new[] { "InsertedById" });
            DropIndex("dbo.MDQrCode", new[] { "IsDeleted" });
            DropTable("dbo.MDQrCode",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDQrCode_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
