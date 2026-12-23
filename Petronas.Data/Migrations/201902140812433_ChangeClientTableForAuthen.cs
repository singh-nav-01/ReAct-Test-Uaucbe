namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;

    public partial class ChangeClientTableForAuthen : DbMigration
    {
        public override void Up()
        {
            AlterTableAnnotations(
                "dbo.AuditClient",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Secret = c.String(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    ApplicationType = c.Int(nullable: false),
                    Active = c.Boolean(nullable: false),
                    RefreshTokenLifeTime = c.Int(nullable: false),
                    AllowedOrigin = c.String(maxLength: 100),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, AnnotationValues>
                {
                    {
                        "DynamicFilter_AuditClient_IsDeleted",
                        new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
                    },
                    {
                        "DynamicFilter_AuditUser_IsDeleted",
                        new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
                    },
                });

            AddColumn("dbo.AuditClient", "IsActive", c => c.Boolean(nullable: false));
            AddColumn("dbo.RefreshToken", "AuditClientId", c => c.Guid(nullable: false));
            CreateIndex("dbo.RefreshToken", "AuditClientId");
            AddForeignKey("dbo.RefreshToken", "AuditClientId", "dbo.AuditClient", "Id");
            DropColumn("dbo.RefreshToken", "ClientId");
        }

        public override void Down()
        {
            AddColumn("dbo.RefreshToken", "ClientId", c => c.String(nullable: false, maxLength: 50));
            DropForeignKey("dbo.RefreshToken", "AuditClientId", "dbo.AuditClient");
            DropIndex("dbo.RefreshToken", new[] { "AuditClientId" });
            DropColumn("dbo.RefreshToken", "AuditClientId");
            DropColumn("dbo.AuditClient", "IsActive");
            AlterTableAnnotations(
                "dbo.AuditClient",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Secret = c.String(nullable: false),
                    Name = c.String(nullable: false, maxLength: 100),
                    ApplicationType = c.Int(nullable: false),
                    Active = c.Boolean(nullable: false),
                    RefreshTokenLifeTime = c.Int(nullable: false),
                    AllowedOrigin = c.String(maxLength: 100),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, AnnotationValues>
                {
                    {
                        "DynamicFilter_AuditClient_IsDeleted",
                        new AnnotationValues(oldValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition", newValue: null)
                    },
                    {
                        "DynamicFilter_AuditUser_IsDeleted",
                        new AnnotationValues(oldValue: null, newValue: "EntityFramework.DynamicFilters.DynamicFilterDefinition")
                    },
                });

        }
    }
}
