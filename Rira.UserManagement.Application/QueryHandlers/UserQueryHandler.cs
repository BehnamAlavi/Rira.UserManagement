using Framework.Application;
using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Application.Contracts.Dtos;
using Rira.UserManagement.Application.Contracts.Queries;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application.Contracts.QueryHandlers
{
    public class UserQueryHandler : IUserQueryHandler
    {
        private readonly IUserReadRepository userReadRepository;
        public UserQueryHandler(IUserReadRepository userReadRepository)
        {
            this.userReadRepository = userReadRepository;
        }
        public async Task<FindUserByQResult> HandleQuery(FindUserBy query)
        {
            FindUserByQResult result = new FindUserByQResult();
           var users =  await this.userReadRepository.GetUserReadAllAsync(query);

            result.Data = users.Select(ur => new UserDto {  UserId = ur.Id.ToString(), SSN = ur.NationalCode, Name = ur.FirstName, Email= ur.Email, LastName = ur.LastName  }).ToList();

            //TODO: For when the query is paged guery which does the pagination in db level.
            //result.Total = users.Count;

            return result;

        }
    }
}
