using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories
{
    public interface IUserWriteRepository
    {
        Task AddUser(UserReadModel userReadModel);
        Task EditUser(UserReadModel userReadModel);
        Task DeleteUser(UserReadModel userReadModel);

    }
}
