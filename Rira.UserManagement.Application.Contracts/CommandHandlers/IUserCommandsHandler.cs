using Framework.Application;
using Rira.UserManagement.Application.Contracts.Commands;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Rira.UserManagement.Application.Contracts.CommandHandlers
{
    //TODO: Inherit from at least two ICommandHandler<CreateUser> and ICommandHandler<ChangeUserAttributes> exist in the Framework.Core
    public interface IUserCommandsHandler : ICommandHandler<CreateUser>, ICommandHandler<ChangeUserAttributes>
    {
    }
}
