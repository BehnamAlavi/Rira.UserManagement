using Framework.Application;
using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Application.Contracts.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application.Contracts.QueryHandlers
{
    public interface IUserQueryHandler : IQueryHandler<FindUserBy, FindUserByQResult>
    {
    }
}
