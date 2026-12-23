namespace Petronas.Data.Migrations
{
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;

    public partial class CodefirstforalltableUAUC : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActionItemOtherActionParty",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ActionItemId = c.Guid(nullable: false),
                    UserName = c.String(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItemOtherActionParty_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ActionItem", t => t.ActionItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ActionItemId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.ActionItem",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    FindingId = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    ActionDescription = c.String(maxLength: 100),
                    ActionTypeId = c.Guid(nullable: false),
                    Recommendation = c.String(),
                    ShareToExternalLocation = c.String(maxLength: 4000),
                    ShareToInternalLocation = c.String(maxLength: 4000),
                    PriorityId = c.Guid(nullable: false),
                    DueDate = c.DateTime(nullable: false),
                    RevisedDueDate = c.DateTime(),
                    ActionParty = c.String(maxLength: 255),
                    OtherActionParties = c.String(maxLength: 4000),
                    ReassignedActionParty = c.String(maxLength: 255),
                    ReassignmentApprover = c.String(maxLength: 255),
                    ActionVerifier = c.String(maxLength: 255),
                    CompletionStatusId = c.Guid(nullable: false),
                    CompletionRemark = c.String(),
                    CompletionDate = c.DateTime(),
                    SubmittedBy = c.Guid(),
                    SubmittedDate = c.DateTime(),
                    HasApprovedRevisedDueDate = c.Boolean(nullable: false),
                    PreStateId = c.Guid(),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsVerified = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItem_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Finding", t => t.FindingId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.FindingId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.ActionItemRecommendedLocation",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ActionItemId = c.Guid(nullable: false),
                    LocationId = c.Guid(nullable: false),
                    IsORCF = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItemRecommendedLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ActionItem", t => t.ActionItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ActionItemId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.ActionVerifiers",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    ActionItemId = c.Guid(nullable: false),
                    UserName = c.String(),
                    IsVerified = c.Boolean(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionVerifier_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ActionItem", t => t.ActionItemId)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.ActionItemId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.Finding",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    FindingCategoryId = c.Guid(nullable: false),
                    FindingDetails = c.String(),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Finding_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    ReportNo = c.String(nullable: false, maxLength: 255),
                    IsSubmitOwnReport = c.Boolean(nullable: false),
                    TypeOfSubmission = c.String(maxLength: 255),
                    Reporter = c.String(maxLength: 255),
                    Department = c.String(maxLength: 255),
                    ObservationDateTime = c.DateTime(nullable: false),
                    LocationId = c.Guid(),
                    ExactLocation = c.String(maxLength: 255),
                    Observation = c.String(),
                    HazardDescription = c.String(),
                    CorrectionImmediateAction = c.String(),
                    CorrectionImmediateActionStatusId = c.Guid(nullable: false),
                    IsUnsafeAct = c.Boolean(nullable: false),
                    IsUnsafeCondition = c.Boolean(nullable: false),
                    IsNearMiss = c.Boolean(nullable: false),
                    IsProcessSafety = c.Boolean(nullable: false),
                    HazardClassification = c.String(maxLength: 50),
                    EndorserUserName = c.String(maxLength: 255),
                    Checklist = c.String(maxLength: 4000),
                    OtherChecklists = c.String(maxLength: 255),
                    Activity = c.String(maxLength: 100),
                    HasSubmittedAllFindings = c.Boolean(nullable: false),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsRelatedToIncident = c.Boolean(),
                    IsRelatedToZeto = c.Boolean(),
                    StopWork = c.Boolean(),
                    EndorsedDate = c.DateTime(),
                    SubmittedDate = c.DateTime(),
                    IsSafeAct = c.Boolean(nullable: false),
                    IsRegisteredUser = c.Boolean(nullable: false),
                    ActionTaken = c.String(),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.NearMissReport",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    RunningNumber = c.Int(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    Q1 = c.String(maxLength: 255),
                    Q2 = c.String(maxLength: 255),
                    Q3 = c.String(maxLength: 255),
                    Q4 = c.String(maxLength: 255),
                    Q5 = c.String(maxLength: 255),
                    RootCause = c.String(maxLength: 255),
                    RootCauseCategory = c.String(maxLength: 4000),
                    OtherRootCauses = c.String(maxLength: 255),
                    IsHighPotential = c.Boolean(),
                    IsFinished = c.Boolean(nullable: false),
                    GeneratedIncidentId = c.Guid(),
                    GeneratedIncidentNo = c.String(maxLength: 255),
                    WorkflowInstanceId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NearMissReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.NearMissRootCauseCategory",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    NearMissReportId = c.Guid(nullable: false),
                    RootCauseId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NearMissRootCauseCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.NearMissReport", t => t.NearMissReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.NearMissReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCReportChecklist",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    ChecklistId = c.Guid(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportChecklist_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

            CreateTable(
                "dbo.UAUCReportOtherEndorser",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    UAUCReportId = c.Guid(nullable: false),
                    UserName = c.String(nullable: false),
                    IsDeleted = c.Boolean(nullable: false),
                    InsertedById = c.Guid(nullable: false),
                    InsertedAt = c.DateTime(nullable: false),
                    UpdatedById = c.Guid(nullable: false),
                    UpdatedAt = c.DateTime(nullable: false),
                },
                annotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherEndorser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.InsertedById)
                .ForeignKey("dbo.UAUCReport", t => t.UAUCReportId)
                .ForeignKey("dbo.AspNetUsers", t => t.UpdatedById)
                .Index(t => t.UAUCReportId)
                .Index(t => t.IsDeleted)
                .Index(t => t.InsertedById)
                .Index(t => t.UpdatedById);

        }

        public override void Down()
        {
            DropForeignKey("dbo.UAUCReportOtherEndorser", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportOtherEndorser", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportOtherEndorser", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItemOtherActionParty", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItemOtherActionParty", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Finding", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportChecklist", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReportChecklist", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.UAUCReportChecklist", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NearMissReport", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NearMissReport", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.NearMissRootCauseCategory", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NearMissRootCauseCategory", "NearMissReportId", "dbo.NearMissReport");
            DropForeignKey("dbo.NearMissRootCauseCategory", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.NearMissReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.UAUCReport", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.Finding", "UAUCReportId", "dbo.UAUCReport");
            DropForeignKey("dbo.Finding", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItem", "FindingId", "dbo.Finding");
            DropForeignKey("dbo.ActionVerifiers", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionVerifiers", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionVerifiers", "ActionItemId", "dbo.ActionItem");
            DropForeignKey("dbo.ActionItemRecommendedLocation", "UpdatedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItemRecommendedLocation", "InsertedById", "dbo.AspNetUsers");
            DropForeignKey("dbo.ActionItemRecommendedLocation", "ActionItemId", "dbo.ActionItem");
            DropForeignKey("dbo.ActionItemOtherActionParty", "ActionItemId", "dbo.ActionItem");
            DropIndex("dbo.UAUCReportOtherEndorser", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportOtherEndorser", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportOtherEndorser", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportOtherEndorser", new[] { "UAUCReportId" });
            DropIndex("dbo.UAUCReportChecklist", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReportChecklist", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReportChecklist", new[] { "IsDeleted" });
            DropIndex("dbo.UAUCReportChecklist", new[] { "UAUCReportId" });
            DropIndex("dbo.NearMissRootCauseCategory", new[] { "UpdatedById" });
            DropIndex("dbo.NearMissRootCauseCategory", new[] { "InsertedById" });
            DropIndex("dbo.NearMissRootCauseCategory", new[] { "IsDeleted" });
            DropIndex("dbo.NearMissRootCauseCategory", new[] { "NearMissReportId" });
            DropIndex("dbo.NearMissReport", new[] { "UpdatedById" });
            DropIndex("dbo.NearMissReport", new[] { "InsertedById" });
            DropIndex("dbo.NearMissReport", new[] { "IsDeleted" });
            DropIndex("dbo.NearMissReport", new[] { "UAUCReportId" });
            DropIndex("dbo.UAUCReport", new[] { "UpdatedById" });
            DropIndex("dbo.UAUCReport", new[] { "InsertedById" });
            DropIndex("dbo.UAUCReport", new[] { "IsDeleted" });
            DropIndex("dbo.Finding", new[] { "UpdatedById" });
            DropIndex("dbo.Finding", new[] { "InsertedById" });
            DropIndex("dbo.Finding", new[] { "IsDeleted" });
            DropIndex("dbo.Finding", new[] { "UAUCReportId" });
            DropIndex("dbo.ActionVerifiers", new[] { "UpdatedById" });
            DropIndex("dbo.ActionVerifiers", new[] { "InsertedById" });
            DropIndex("dbo.ActionVerifiers", new[] { "IsDeleted" });
            DropIndex("dbo.ActionVerifiers", new[] { "ActionItemId" });
            DropIndex("dbo.ActionItemRecommendedLocation", new[] { "UpdatedById" });
            DropIndex("dbo.ActionItemRecommendedLocation", new[] { "InsertedById" });
            DropIndex("dbo.ActionItemRecommendedLocation", new[] { "IsDeleted" });
            DropIndex("dbo.ActionItemRecommendedLocation", new[] { "ActionItemId" });
            DropIndex("dbo.ActionItem", new[] { "UpdatedById" });
            DropIndex("dbo.ActionItem", new[] { "InsertedById" });
            DropIndex("dbo.ActionItem", new[] { "IsDeleted" });
            DropIndex("dbo.ActionItem", new[] { "FindingId" });
            DropIndex("dbo.ActionItemOtherActionParty", new[] { "UpdatedById" });
            DropIndex("dbo.ActionItemOtherActionParty", new[] { "InsertedById" });
            DropIndex("dbo.ActionItemOtherActionParty", new[] { "IsDeleted" });
            DropIndex("dbo.ActionItemOtherActionParty", new[] { "ActionItemId" });
            DropTable("dbo.UAUCReportOtherEndorser",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportOtherEndorser_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCReportChecklist",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReportChecklist_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.NearMissRootCauseCategory",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NearMissRootCauseCategory_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.NearMissReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_NearMissReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.UAUCReport",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_UAUCReport_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.Finding",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_Finding_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.ActionVerifiers",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionVerifier_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.ActionItemRecommendedLocation",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItemRecommendedLocation_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.ActionItem",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItem_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
            DropTable("dbo.ActionItemOtherActionParty",
                removedAnnotations: new Dictionary<string, object>
                {
                    { "DynamicFilter_ActionItemOtherActionParty_IsDeleted", "EntityFramework.DynamicFilters.DynamicFilterDefinition" },
                });
        }
    }
}
