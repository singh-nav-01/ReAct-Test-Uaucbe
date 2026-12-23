namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class Petronas : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ActionPartyType", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionPartyType", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ComputerType", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ComputerType", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FindingClarification", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FindingClarification", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FindingStatus", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.FindingStatus", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Gender", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Gender", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HcuOpu", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.HcuOpu", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.IllnessDiagnosis", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.IllnessDiagnosis", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.JobNature", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.JobNature", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Location", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Location", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MaritalStatus", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.MaritalStatus", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NumberOfChildren", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NumberOfChildren", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.OtherAccessoryComputer", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.OtherAccessoryComputer", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.PercentageAtWorkstation", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.PercentageAtWorkstation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Position", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Position", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SymptomsExperienced", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.SymptomsExperienced", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.YearWorkingInPetronas", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.YearWorkingInPetronas", "UpdatedById", "dbo.AspNetUsers");
            DropIndex("dbo.ActionPartyType", new[] { "IsDeleted" });
            DropIndex("dbo.ActionPartyType", new[] { "InsertedById" });
            DropIndex("dbo.ActionPartyType", new[] { "UpdatedById" });
            DropIndex("dbo.ComputerType", new[] { "IsDeleted" });
            DropIndex("dbo.ComputerType", new[] { "InsertedById" });
            DropIndex("dbo.ComputerType", new[] { "UpdatedById" });
            DropIndex("dbo.FindingClarification", new[] { "IsDeleted" });
            DropIndex("dbo.FindingClarification", new[] { "InsertedById" });
            DropIndex("dbo.FindingClarification", new[] { "UpdatedById" });
            DropIndex("dbo.FindingStatus", new[] { "IsDeleted" });
            DropIndex("dbo.FindingStatus", new[] { "InsertedById" });
            DropIndex("dbo.FindingStatus", new[] { "UpdatedById" });
            DropIndex("dbo.Gender", new[] { "IsDeleted" });
            DropIndex("dbo.Gender", new[] { "InsertedById" });
            DropIndex("dbo.Gender", new[] { "UpdatedById" });
            DropIndex("dbo.HcuOpu", new[] { "IsDeleted" });
            DropIndex("dbo.HcuOpu", new[] { "InsertedById" });
            DropIndex("dbo.HcuOpu", new[] { "UpdatedById" });
            DropIndex("dbo.IllnessDiagnosis", new[] { "IsDeleted" });
            DropIndex("dbo.IllnessDiagnosis", new[] { "InsertedById" });
            DropIndex("dbo.IllnessDiagnosis", new[] { "UpdatedById" });
            DropIndex("dbo.JobNature", new[] { "IsDeleted" });
            DropIndex("dbo.JobNature", new[] { "InsertedById" });
            DropIndex("dbo.JobNature", new[] { "UpdatedById" });
            DropIndex("dbo.Location", new[] { "IsDeleted" });
            DropIndex("dbo.Location", new[] { "InsertedById" });
            DropIndex("dbo.Location", new[] { "UpdatedById" });
            DropIndex("dbo.MaritalStatus", new[] { "IsDeleted" });
            DropIndex("dbo.MaritalStatus", new[] { "InsertedById" });
            DropIndex("dbo.MaritalStatus", new[] { "UpdatedById" });
            DropIndex("dbo.NumberOfChildren", new[] { "IsDeleted" });
            DropIndex("dbo.NumberOfChildren", new[] { "InsertedById" });
            DropIndex("dbo.NumberOfChildren", new[] { "UpdatedById" });
            DropIndex("dbo.OtherAccessoryComputer", new[] { "IsDeleted" });
            DropIndex("dbo.OtherAccessoryComputer", new[] { "InsertedById" });
            DropIndex("dbo.OtherAccessoryComputer", new[] { "UpdatedById" });
            DropIndex("dbo.PercentageAtWorkstation", new[] { "IsDeleted" });
            DropIndex("dbo.PercentageAtWorkstation", new[] { "InsertedById" });
            DropIndex("dbo.PercentageAtWorkstation", new[] { "UpdatedById" });
            DropIndex("dbo.Position", new[] { "IsDeleted" });
            DropIndex("dbo.Position", new[] { "InsertedById" });
            DropIndex("dbo.Position", new[] { "UpdatedById" });
            DropIndex("dbo.SymptomsExperienced", new[] { "IsDeleted" });
            DropIndex("dbo.SymptomsExperienced", new[] { "InsertedById" });
            DropIndex("dbo.SymptomsExperienced", new[] { "UpdatedById" });
            DropIndex("dbo.YearWorkingInPetronas", new[] { "IsDeleted" });
            DropIndex("dbo.YearWorkingInPetronas", new[] { "InsertedById" });
            DropIndex("dbo.YearWorkingInPetronas", new[] { "UpdatedById" });
            DropTable("dbo.ActionPartyType",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionPartyType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.ComputerType",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ComputerType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FindingClarification",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FindingClarification_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.FindingStatus",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FindingStatus_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Gender",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Gender_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.HcuOpu",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HcuOpu_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.IllnessDiagnosis",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_IllnessDiagnosis_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.JobNature",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_JobNature_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Location",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Location_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.MaritalStatus",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MaritalStatus_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.NumberOfChildren",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NumberOfChildren_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.OtherAccessoryComputer",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_OtherAccessoryComputer_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.PercentageAtWorkstation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_PercentageAtWorkstation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Position",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Position_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.SymptomsExperienced",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SymptomsExperienced_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.YearWorkingInPetronas",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_YearWorkingInPetronas_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }

        public override void Down()
        {
            CreateTable(
                "dbo.YearWorkingInPetronas",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_YearWorkingInPetronas_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.SymptomsExperienced",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_SymptomsExperienced_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Position",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Position_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.PercentageAtWorkstation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_PercentageAtWorkstation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.OtherAccessoryComputer",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_OtherAccessoryComputer_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.NumberOfChildren",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NumberOfChildren_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.MaritalStatus",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_MaritalStatus_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Location",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Location_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.JobNature",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_JobNature_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.IllnessDiagnosis",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_IllnessDiagnosis_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.HcuOpu",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_HcuOpu_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Gender",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Gender_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FindingStatus",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FindingStatus_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.FindingClarification",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_FindingClarification_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.ComputerType",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ComputerType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.ActionPartyType",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    Name = c.String(),
                    Description = c.String(),
                    Order = c.Int(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionPartyType_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id);

            CreateIndex("dbo.YearWorkingInPetronas", "UpdatedById");
            CreateIndex("dbo.YearWorkingInPetronas", "InsertedById");
            CreateIndex("dbo.YearWorkingInPetronas", "IsDeleted");
            CreateIndex("dbo.SymptomsExperienced", "UpdatedById");
            CreateIndex("dbo.SymptomsExperienced", "InsertedById");
            CreateIndex("dbo.SymptomsExperienced", "IsDeleted");
            CreateIndex("dbo.Position", "UpdatedById");
            CreateIndex("dbo.Position", "InsertedById");
            CreateIndex("dbo.Position", "IsDeleted");
            CreateIndex("dbo.PercentageAtWorkstation", "UpdatedById");
            CreateIndex("dbo.PercentageAtWorkstation", "InsertedById");
            CreateIndex("dbo.PercentageAtWorkstation", "IsDeleted");
            CreateIndex("dbo.OtherAccessoryComputer", "UpdatedById");
            CreateIndex("dbo.OtherAccessoryComputer", "InsertedById");
            CreateIndex("dbo.OtherAccessoryComputer", "IsDeleted");
            CreateIndex("dbo.NumberOfChildren", "UpdatedById");
            CreateIndex("dbo.NumberOfChildren", "InsertedById");
            CreateIndex("dbo.NumberOfChildren", "IsDeleted");
            CreateIndex("dbo.MaritalStatus", "UpdatedById");
            CreateIndex("dbo.MaritalStatus", "InsertedById");
            CreateIndex("dbo.MaritalStatus", "IsDeleted");
            CreateIndex("dbo.Location", "UpdatedById");
            CreateIndex("dbo.Location", "InsertedById");
            CreateIndex("dbo.Location", "IsDeleted");
            CreateIndex("dbo.JobNature", "UpdatedById");
            CreateIndex("dbo.JobNature", "InsertedById");
            CreateIndex("dbo.JobNature", "IsDeleted");
            CreateIndex("dbo.IllnessDiagnosis", "UpdatedById");
            CreateIndex("dbo.IllnessDiagnosis", "InsertedById");
            CreateIndex("dbo.IllnessDiagnosis", "IsDeleted");
            CreateIndex("dbo.HcuOpu", "UpdatedById");
            CreateIndex("dbo.HcuOpu", "InsertedById");
            CreateIndex("dbo.HcuOpu", "IsDeleted");
            CreateIndex("dbo.Gender", "UpdatedById");
            CreateIndex("dbo.Gender", "InsertedById");
            CreateIndex("dbo.Gender", "IsDeleted");
            CreateIndex("dbo.FindingStatus", "UpdatedById");
            CreateIndex("dbo.FindingStatus", "InsertedById");
            CreateIndex("dbo.FindingStatus", "IsDeleted");
            CreateIndex("dbo.FindingClarification", "UpdatedById");
            CreateIndex("dbo.FindingClarification", "InsertedById");
            CreateIndex("dbo.FindingClarification", "IsDeleted");
            CreateIndex("dbo.ComputerType", "UpdatedById");
            CreateIndex("dbo.ComputerType", "InsertedById");
            CreateIndex("dbo.ComputerType", "IsDeleted");
            CreateIndex("dbo.ActionPartyType", "UpdatedById");
            CreateIndex("dbo.ActionPartyType", "InsertedById");
            CreateIndex("dbo.ActionPartyType", "IsDeleted");
            AddForeignKey("dbo.YearWorkingInPetronas", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.YearWorkingInPetronas", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.SymptomsExperienced", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.SymptomsExperienced", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Position", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Position", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.PercentageAtWorkstation", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.PercentageAtWorkstation", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.OtherAccessoryComputer", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.OtherAccessoryComputer", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.NumberOfChildren", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.NumberOfChildren", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.MaritalStatus", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.MaritalStatus", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Location", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Location", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.JobNature", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.JobNature", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.IllnessDiagnosis", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.IllnessDiagnosis", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.HcuOpu", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.HcuOpu", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Gender", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.Gender", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FindingStatus", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FindingStatus", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FindingClarification", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.FindingClarification", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.ComputerType", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.ComputerType", "InsertedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.ActionPartyType", "UpdatedById", "dbo.AspNetUsers", "Id");
            AddForeignKey("dbo.ActionPartyType", "InsertedById", "dbo.AspNetUsers", "Id");
        }
    }
}
