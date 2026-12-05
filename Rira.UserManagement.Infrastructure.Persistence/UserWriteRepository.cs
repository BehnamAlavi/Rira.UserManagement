using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Persistence
{
    public class UserWriteRepository : IUserWriteRepository
    {
        private readonly UserMngReadModelDbContext _userMngReadModelDbContext;
        public UserWriteRepository(UserMngReadModelDbContext userMngReadModelDbContext)
        {
           _userMngReadModelDbContext = userMngReadModelDbContext; 
        }
        public async Task AddUser(UserReadModel userReadModel)
        {
            await _userMngReadModelDbContext.AddAsync(userReadModel);
            //await _userMngReadModelDbContext.SaveChangesAsync();
        }

        public Task DeleteUser(UserReadModel userReadModel)
        {
            throw new NotImplementedException();
        }

        public Task EditUser(UserReadModel userReadModel)
        {
            throw new NotImplementedException();
        }
    }
}
