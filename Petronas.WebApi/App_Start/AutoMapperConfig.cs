using AutoMapper;
using IP.Products.Model.UAUCIntegration;
using Petronas.Domain.Commands.Feedback;
using Petronas.Domain.Models;
using Petronas.Domain.Models.Workflow;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using Petronas.Model.Entities;
using Petronas.Model.Entities.MasterData;
using Petronas.Model.Entities.UAUC;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.UAUC.Models;

namespace Petronas.WebApi
{
    ///<Summary>
    /// 
    ///</Summary>
    public static class AutoMapperConfig
    {
        ///<Summary>
        /// 
        ///</Summary>
        public static void Register()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMap<WorkflowConfigurationModel, WorkflowConfiguration>();
                cfg.CreateMap<WorkflowStateModel, WorkflowState>();
                cfg.CreateMap<WorkflowControlModel, WorkflowControl>();
                cfg.CreateMap<WorkflowActorModel, WorkflowActor>();
                cfg.CreateMap<WorkflowParameterModel, WorkflowParameter>();
                cfg.CreateMap<WorkflowStateCommandModel, WorkflowStateCommand>();
                cfg.CreateMap<WorkflowStateCommandAuthorizeModel, WorkflowStateCommandAuthorize>();
                cfg.CreateMap<WorkflowStateControlModel, WorkflowStateControl>();
                cfg.CreateMap<WorkflowStateControlAuthorizeModel, WorkflowStateControlAuthorize>();
                cfg.CreateMap<WorkflowStateTaskModel, WorkflowStateTask>();
                cfg.CreateMap<WorkflowStateTaskAuthorizeModel, WorkflowStateTaskAuthorize>();
                cfg.CreateMap<WorkflowStateEmailModel, WorkflowStateEmail>();
                cfg.CreateMap<WorkflowStateEmailAuthorizeModel, WorkflowStateEmailAuthorize>();

                //cfg.CreateMap<AttachmentIntegrationModel, Attachment>();
                //cfg.CreateMap<Attachment, AttachmentIntegrationModel>();
                cfg.CreateMap<ImportItem, UAUCReport>();

                cfg.CreateMap<UAUCReportIntegrationModel, UAUCReport>()
                    .ForMember(vm => vm.InsertedById, m => m.MapFrom(i => i.InsertedBy))
                    .ForMember(vm => vm.UpdatedById, m => m.MapFrom(i => i.UpdatedBy))
                    .ForMember(vm => vm.InsertedBy, m => m.Ignore())
                    .ForMember(vm => vm.UpdatedBy, m => m.Ignore());
                cfg.CreateMap<Petronas.Model.Entities.MDLocation, LocationIntegrationModel>()
                    .ForMember(vm => vm.ParentLocationId, m => m.MapFrom(i => i.LocationParentId))
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.MDActivity, ActivityIntegrationViewModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.MDCheckList, CheckListIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.MDCheckListEnterpriseMapping, CheckListIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.MDSWACategory, SWACategoryIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.Finding, FindingIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.ActionItem, ActionItemIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.ActionItemOtherActionParty, ActionItemOtherActionPartyIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.ActionVerifier, ActionVerifiersIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.UAUCReport, UAUCReportIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));
                cfg.CreateMap<Petronas.Model.Entities.Identity.ApplicationUser, UserProfileIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById))
                    .ForMember(vm => vm.Emails, m => m.MapFrom(i => i.Email));
                cfg.CreateMap<Petronas.Model.Entities.MDRoleGroupProperty, EndorserListLocationIntegrationModel>()
                    .ForMember(vm => vm.InsertedBy, m => m.MapFrom(i => i.InsertedById))
                    .ForMember(vm => vm.UpdatedBy, m => m.MapFrom(i => i.UpdatedById));

                cfg.CreateMap<UAUCReportOtherObserver, OtherObserverListIntegrationModel>();
                cfg.CreateMap<UAUCReportOtherEndorser, OtherEndorserListIntegrationModel>();
                cfg.CreateMap<UAUCReportOtherResumptionAuthority, OtherResumptionAuthorityListIntegrationModel>();
                cfg.CreateMap<ActionItemOtherActionParty, ActionItemOtherActionPartyIntegrationModel>();
                cfg.CreateMap<ActionVerifier, ActionVerifiersIntegrationModel>();
                cfg.CreateMap<CheckListViewModel, MDCheckList>();
                cfg.CreateMap<MDEnterprise, MDEnterpriseViewModel>();
                cfg.CreateMap<MDOrganization, OrganizationIntegrationModel>();
                cfg.CreateMap<Feedback, FeedbackDto>();
                cfg.CreateMap<ActionItem, ActionItemWorkflowModel>();
                cfg.CreateMap<ActionItem, ActionItemWorkflowExecutionModel>();
            });
        }
    }
}