using Microsoft.Owin.Security.Infrastructure;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    public class SimpleRefreshTokenProvider : IAuthenticationTokenProvider
    {
        ///<Summary>
        /// 
        ///</Summary>
        public SimpleRefreshTokenProvider()
        {
        }
        ///<Summary>
        /// 
        ///</Summary>
        public async Task CreateAsync(AuthenticationTokenCreateContext context)
        {
            // Check whether ticket contains client id or not.
            if (!context.Ticket.Properties.Dictionary.ContainsKey(Constant.UserClaimType.ClientId))
                return;

            // Find client id from ticket.
            var clientId = context.Ticket.Properties.Dictionary[Constant.UserClaimType.ClientId];
            if (string.IsNullOrEmpty(clientId))
                return;

            var subject = context.Ticket?.Identity?.Name;
            if (string.IsNullOrEmpty(subject))
                return;

            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                // Find audit client item from database.
                var auditClientItemId = unitOfWork.AuditClientRepository.GetQuery(d => d.Name == clientId).Select(d => d.Id).FirstOrDefault();
                if (auditClientItemId == Guid.Empty)
                    return;

                // Get information which is requested from client.
                var formRequest = await context.Request.ReadFormAsync();
                var refreshTokenId = formRequest["refresh_token"];

                // No refresh token id has been found. Initialize a new one.
                if (string.IsNullOrEmpty(refreshTokenId))
                {
                    RefreshExpiredOrAddToken(unitOfWork, context, auditClientItemId);
                    return;
                }

                var hashedTokenId = CommonHelper.GetHash(refreshTokenId);
                var refreshToken = unitOfWork.RefreshTokenRepository.GetQuery(x => x.AuditClientId == auditClientItemId && x.RefreshTokenId == hashedTokenId)
                    .FirstOrDefault();

                // No token is found
                if (refreshToken == null)
                {
                    RefreshExpiredOrAddToken(unitOfWork, context, auditClientItemId);
                    return;
                }

                // Updat token information.
                var refreshTokenLifeTime = context.OwinContext.Get<string>("as:clientRefreshTokenLifeTime");
                refreshToken.IssuedUtc = DateTime.Now;
                refreshToken.ExpiresUtc = DateTime.Now.AddMinutes(Convert.ToDouble(refreshTokenLifeTime));
                refreshToken.UpdatedAt = DateTime.Now;

                context.Ticket.Properties.IssuedUtc = refreshToken.IssuedUtc;
                context.Ticket.Properties.ExpiresUtc = refreshToken.ExpiresUtc;
                refreshToken.ProtectedTicket = context.SerializeTicket();

                unitOfWork.RefreshTokenRepository.Update(refreshToken);
                await unitOfWork.SaveChangesAsync();

                context.SetToken(refreshTokenId);
            }
        }

        /// <summary>
        /// Refresh expired token or create a new one if no token has been issued.
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="context"></param>
        /// <param name="auditClientItemId"></param>
        private void RefreshExpiredOrAddToken(IPetronasUnitOfWork unitOfWork, AuthenticationTokenCreateContext context, Guid auditClientItemId)
        {
            var refreshTokenId = Guid.NewGuid().ToString("n");
            var refreshTokenLifeTime = context.OwinContext.Get<string>("as:clientRefreshTokenLifeTime");
            var token = new RefreshToken()
            {
                Id = Guid.NewGuid(),
                AuditClientId = auditClientItemId,
                Subject = context.Ticket.Identity.Name,
                IssuedUtc = DateTime.Now,
                ExpiresUtc = DateTime.Now.AddMinutes(Convert.ToDouble(refreshTokenLifeTime)),
                RefreshTokenId = CommonHelper.GetHash(refreshTokenId),
            };

            context.Ticket.Properties.IssuedUtc = token.IssuedUtc;
            context.Ticket.Properties.ExpiresUtc = token.ExpiresUtc;
            token.ProtectedTicket = context.SerializeTicket();

            unitOfWork.RefreshTokenRepository.Add(token);

            // Find User, then add Last Login Date
            var userItem = unitOfWork.UserRepository.GetQuery(d => d.UserName == context.Ticket.Identity.Name).FirstOrDefault();
            if (userItem != null)
            {
                userItem.LastLoginDate = token.IssuedUtc;
                unitOfWork.UserRepository.Update(userItem);
            }

            var hasTokenUpdated = unitOfWork.SaveChanges() > 0;
            if (!hasTokenUpdated)
                return;

            context.SetToken(refreshTokenId);
        }

        /// <summary>
        /// Called when a refresh token is requested.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task ReceiveAsync(AuthenticationTokenReceiveContext context)
        {
            var hashedTokenId = CommonHelper.GetHash(context.Token);
            var formRequest = await context.Request.ReadFormAsync();
            var clientId = formRequest["client_id"];

            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                var auditClientItem = unitOfWork.AuditClientRepository.GetQuery(d => d.Name == clientId).FirstOrDefault();
                if (auditClientItem == null) return;

                var protectedTicket = unitOfWork.RefreshTokenRepository.GetQuery(x => x.AuditClientId == auditClientItem.Id && x.RefreshTokenId == hashedTokenId)
                    .Select(d => d.ProtectedTicket)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(protectedTicket))
                    return;

                context.DeserializeTicket(protectedTicket);
            }
        }
        ///<Summary>
        /// 
        ///</Summary>
        public void Create(AuthenticationTokenCreateContext context)
        {
            throw new NotImplementedException();
        }
        ///<Summary>
        /// 
        ///</Summary>
        public void Receive(AuthenticationTokenReceiveContext context)
        {
            throw new NotImplementedException();
        }
    }
}
