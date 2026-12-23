namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class Add_FiveStarTenant : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MDFiveStarTenant",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        TenantName = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFiveStarTenant_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);
            
            AddColumn("dbo.FiveStarRatingSubmission", "ProductName", c => c.String());
            AddColumn("dbo.MDFiveStarRating", "MDFiveStarTenantId", c => c.Guid());
            CreateIndex("dbo.MDFiveStarRating", "MDFiveStarTenantId");
            AddForeignKey("dbo.MDFiveStarRating", "MDFiveStarTenantId", "dbo.MDFiveStarTenant", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MDFiveStarTenant", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MDFiveStarRating", "MDFiveStarTenantId", "dbo.MDFiveStarTenant");
            DropForeignKey("dbo.MDFiveStarTenant", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.MDFiveStarTenant", new[] { "UpdatedById" });
            DropIndex("dbo.MDFiveStarTenant", new[] { "InsertedById" });
            DropIndex("dbo.MDFiveStarTenant", new[] { "IsDeleted" });
            DropIndex("dbo.MDFiveStarRating", new[] { "MDFiveStarTenantId" });
            DropColumn("dbo.MDFiveStarRating", "MDFiveStarTenantId");
            DropColumn("dbo.FiveStarRatingSubmission", "ProductName");
            DropTable("dbo.MDFiveStarTenant",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MDFiveStarTenant_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
