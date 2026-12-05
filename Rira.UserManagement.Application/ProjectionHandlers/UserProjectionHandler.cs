using Rira.UserManagement.Domain.Contracts.Events.Internal;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ProjectionHandlers;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using Rira.UserManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application;

public class UserProjectionHandler : IUserProjectionHandler
{
    private readonly UserMngReadModelDbContext _userMngReadModelDbContext;
    private readonly IUserWriteRepository _userWriteRepository;
    public UserProjectionHandler(UserMngReadModelDbContext userMngReadModelDbContext, IUserWriteRepository userWriteRepository)
    {
        _userMngReadModelDbContext = userMngReadModelDbContext;
        _userWriteRepository = userWriteRepository;
    }
    public void Handle(UserCreatedV1 @event)
    {
        throw new NotImplementedException();
    }

    public void Handle(UserNSNumberChangedV1 @event)
    {
        throw new NotImplementedException();
    }
}
