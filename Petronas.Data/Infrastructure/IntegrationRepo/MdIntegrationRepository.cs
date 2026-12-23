using Petronas.Core.Common;
using Petronas.Data.Helper;
using Petronas.Model;
using System;
using System.Data.Entity.Core.Objects;

namespace Petronas.Data.Infrastructure
{
    public class MdIntegrationRepository<T> : MdIntegrationRepositoryBase<T, PetronasDbContext> where T : class, IMdEntityBase
    {
        private readonly IUserIdentity _currentUser;

        public MdIntegrationRepository(PetronasDbContext dataContext, IUserIdentity currentUser)
            : base(dataContext)
        {
            _currentUser = currentUser;
        }

        protected override Guid CurrentUserId => _currentUser.UserId;

        protected override string CurrentUserName => _currentUser.UserName;

        public override void Add(T entity)
        {
            var tableName = entity.GetType().Name;
            switch (tableName)
            {
                case "MDLocation":
                    tableName = Constant.TableName.MDLocation;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDLocationType":
                    tableName = Constant.TableName.MDLocationType;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDFindingCategory":
                    tableName = Constant.TableName.MDFindingCategory;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "Priority":
                    tableName = Constant.TableName.Priority;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDCheckList":
                    tableName = Constant.TableName.MDCheckList;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDActivity":
                    tableName = Constant.TableName.MDActivity;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "ActionItem":
                    tableName = Constant.TableName.ActionItem;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "ActionItemOtherActionParty":
                    tableName = Constant.TableName.ActionItemOtherActionParty;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "Finding":
                    tableName = Constant.TableName.Finding;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDSWACategory":
                    tableName = Constant.TableName.MDSWACategory;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "UAUCReport":
                    tableName = Constant.TableName.UAUCReport;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                //case "AspNetUsers":
                //    tableName = Constant.TableName.AspNetUsers;
                //    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                //    break;
                //case "AspNetUserRoles":
                //    tableName = Constant.TableName.AspNetUserRoles;
                //    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                //    break;
                case "RoleGroupPropertyUserMapping":
                    tableName = Constant.TableName.RoleGroupPropertyUserMapping;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
                case "MDOrganization":
                    tableName = Constant.TableName.MDOrganization;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id);
                    break;
            }
            base.Add(entity);
        }

        public override void Update(T entity)
        {
            var tableName = ObjectContext.GetObjectType(entity.GetType()).Name;

            switch (tableName)
            {

                case "MDLocation":
                    tableName = Constant.TableName.MDLocation;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDLocationType":
                    tableName = Constant.TableName.MDLocationType;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDFindingCategory":
                    tableName = Constant.TableName.MDFindingCategory;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "Priority":
                    tableName = Constant.TableName.Priority;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDCheckList":
                    tableName = Constant.TableName.MDCheckList;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDActivity":
                    tableName = Constant.TableName.MDActivity;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "ActionItem":
                    tableName = Constant.TableName.ActionItem;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "ActionItemOtherActionParty":
                    tableName = Constant.TableName.ActionItemOtherActionParty;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "Finding":
                    tableName = Constant.TableName.Finding;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDSWACategory":
                    tableName = Constant.TableName.MDSWACategory;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "UAUCReport":
                    tableName = Constant.TableName.UAUCReport;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                //case "AspNetUsers":
                //    tableName = Constant.TableName.AspNetUsers;
                //    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                //    break;
                //case "AspNetUserRoles":
                //    tableName = Constant.TableName.AspNetUserRoles;
                //    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                //    break;
                case "RoleGroupPropertyUserMapping":
                    tableName = Constant.TableName.RoleGroupPropertyUserMapping;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
                case "MDOrganization":
                    tableName = Constant.TableName.MDOrganization;
                    IntegrationHelper.InsertIntegrationJob(DataContext, _currentUser, tableName, entity.Id, false);
                    break;
            }
            base.Update(entity);
        }


    }
}
