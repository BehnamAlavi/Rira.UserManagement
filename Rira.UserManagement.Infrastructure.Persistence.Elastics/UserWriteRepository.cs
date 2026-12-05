using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Persistence
{
    public class UserWriteRepository : IUserWriteRepository
    {
        public UserWriteRepository()
        {
            
        }
        public async Task AddUser(UserReadModel userReadModel)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteUser(UserReadModel userReadModel)
        {
            throw new NotImplementedException();
        }

        public async Task EditUser(UserReadModel userReadModel)
        {
            throw new NotImplementedException();
        }
    }
}
