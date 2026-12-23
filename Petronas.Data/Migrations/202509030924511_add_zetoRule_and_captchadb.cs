namespace Petronas.Data.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure.Annotations;
    using System.Data.Entity.Migrations;
    
    public partial class add_zetoRule_and_captchadb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Captcha",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Code = c.String(),
                        ExpiredAt = c.DateTime(nullable: false),
                        IsUsed = c.Boolean(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                        InsertedById = c.Guid(nullable: false),
                        InsertedAt = c.DateTime(nullable: false),
                        UpdatedById = c.Guid(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Captcha_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);
            
            AddColumn("dbo.UAUCReport", "IsZezoViolation", c => c.Boolean());
            AddColumn("dbo.UAUCReport", "ZetoRuleId", c => c.Guid());
            DropColumn("dbo.UAUCReport", "ZetoRulesNo");
        }
        
        public override void Down()
        {
            AddColumn("dbo.UAUCReport", "ZetoRulesNo", c => c.String());
            DropForeignKey("dbo.Captcha", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Captcha", "InsertedById", "dbo.AspNetUsers");
            DropIndex("dbo.Captcha", new[] { "UpdatedById" });
            DropIndex("dbo.Captcha", new[] { "InsertedById" });
            DropIndex("dbo.Captcha", new[] { "IsDeleted" });
            DropColumn("dbo.UAUCReport", "ZetoRuleId");
            DropColumn("dbo.UAUCReport", "IsZezoViolation");
            DropTable("dbo.Captcha",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Captcha_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
