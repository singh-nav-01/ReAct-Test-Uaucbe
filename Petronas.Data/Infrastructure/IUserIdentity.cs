using System;

namespace Petronas.Data.Infrastructure
{
    public interface IUserIdentity
    {
        Guid UserId { get; }
        string UserName { get; }
    }
}