using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure.DapperRepo
{
    public class TaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["PetronasDbContext"].ConnectionString;
        }

        // Example method to get data
        public async Task<int> GetInprogressTasks(Guid userId)
        {
            var queryUauc = @"
                        SELECT COUNT(1)
                        FROM dbo.UAUCReport WITH (NOLOCK)
                        WHERE (
                                  (
                                      EndorserUserId = @UserId
                                      OR ResumptionAuthorityId = @UserId
                                  )
                                  AND Status IN ( 'Reverted' )
                              )
                              OR (
                                     InsertedById = @UserId
                                     AND Status IN ( 'Pending Endorsement', 'Pending For Approval' )
                                 )
                                 AND IsDeleted = 0;
";

            var queryActionItem = @"
                            SELECT COUNT(1)
                            FROM dbo.ActionItem ai WITH (NOLOCK)
                                JOIN dbo.UAUCReport r WITH (NOLOCK)
                                    ON ai.UAUCReportId = r.Id
                            WHERE ai.IsDeleted = 0
                                  AND r.IsDeleted = 0
                                  AND
                                  (
                                      (
                                          (
                                              r.EndorserUserId = @UserId
                                              OR r.ResumptionAuthorityId = @UserId
                                          )
                                          AND ai.Status IN ( 'Action Submitted', 'Action Pending Cancelled Approval' )
                                      )
                                      OR
                                      (
                                          ai.ActionPartyId = @UserId
                                          AND ai.Status IN ( 'Action Pending Reassign Action Party Approval',
                                                             'Action Pending Revised Due Date Approval', 'Action Pending Verification'
                                                           )
                                      )
                                  );";
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var uaucCount = await db.ExecuteScalarAsync<int>(queryUauc, new { userId });
                var actionItemCount = await db.ExecuteScalarAsync<int>(queryActionItem, new { userId });
                return uaucCount + actionItemCount;
            }
        }

        public async Task<IEnumerable<TaskModel>> GetTasks(Guid userId)
        {
            var query = @"
                                SELECT t.DueDate,
                                       t.Status
                                FROM dbo.WorkflowTaskView t
                                    JOIN dbo.WorkflowTaskViewAuthorize ta
                                        ON t.Id = ta.WorkflowTaskViewId
                                WHERE t.IsDeleted = 0
                                      AND ta.IsDeleted = 0
                                      AND
                                      (
                                          ta.UserId = @UserId
                                          AND
                                          (
                                              ta.RoleId IS NULL
                                              OR ta.RoleId IN
                                                 (
                                                     SELECT RoleId FROM dbo.AspNetUserRoles WHERE UserId = @UserId
                                                 )
                                          )
                                      )
                                GROUP BY t.Id,
                                         t.DueDate,
                                         t.Status;
";

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return await db.QueryAsync<TaskModel>(query, new { userId });
            }
        }

        public async Task<IEnumerable<Guid>> GetUserIdInRoles(Guid opuId, List<string> roles)
        {
            var query = @"
                                SELECT u.Id
                                FROM dbo.AspNetUsers u WITH (NOLOCK)
                                    JOIN dbo.MDEnterpriseUserMapping m WITH (NOLOCK)
                                        ON u.Id = m.UserId
                                    JOIN dbo.AspNetUserRoles ur WITH (NOLOCK)
                                        ON u.Id = ur.UserId
                                    JOIN dbo.AspNetRoles r WITH (NOLOCK)
                                        ON ur.RoleId = r.Id
                                WHERE m.MDEnterpriseId = @opuId
                                      AND r.Name IN @roles
                                      AND u.IsDeleted = 0
	                                  AND u.IsActive = 1
	                                  AND r.IsDeleted = 0
	                                  AND r.IsActive = 1
                                      AND m.IsDeleted = 0
                                      AND m.IsActive = 1
	                                  GROUP BY u.Id
                                    ";

            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                return await db.QueryAsync<Guid>(query, new { opuId, roles });
            }
        }


        public class TaskModel
        {
            public string Status { get; set; }
            public DateTime? DueDate { get; set; }
        }
    }
}
