using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories
{
    public interface IUserReadRepository
    {
        Task<List<UserReadModel>> GetUserReadAllAsync(FindUserBy findUserBy);
    }
}
