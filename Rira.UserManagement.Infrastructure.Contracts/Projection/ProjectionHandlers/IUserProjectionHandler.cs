using Framework.Core.Events;
using Framework.Domain;
using Rira.UserManagement.Domain.Contracts.Events.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.ProjectionHandlers
{
    public interface IUserProjectionHandler : IEventHandler<UserCreatedV1>, IEventHandler<UserNSNumberChangedV1>
    {
    }
}
