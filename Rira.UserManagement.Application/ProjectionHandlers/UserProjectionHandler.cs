using Framework.Domain;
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
    public async Task Handle(UserCreatedV1 @event)
    {
        await _userWriteRepository.AddUser(new Infrastructure.Contracts.Projection.ReadModels.UserReadModel { Id = Guid.Parse(@event.UserId), Email = @event.Email, FirstName = @event.Name, LastName = @event.LastName, NationalCode = @event.NSNumber }).ConfigureAwait(false);
    }

    public Task Handle(UserNSNumberChangedV1 @event)
    {
        throw new NotImplementedException();
    }

    //public void Handle(UserNSNumberChangedV1 @event)
    //{
    //    throw new NotImplementedException();
    //}
}
