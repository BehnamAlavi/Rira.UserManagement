using Framework.Application;
using Framework.Domain;
using Framework.Infrastructure.Persistence.ES;
using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Domain.Contracts.Events.Internal;
using Rira.UserManagement.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Rira.UserManagement.Application.Contracts.CommandHandlers
{
    //TODO: Inherit from at least two ICommandHandler<CreateUser> and ICommandHandler<ChangeUserAttributes> exist in the Framework.Core
    public class UserCommandsHandler : IUserCommandsHandler
    {
        private readonly IEventSourceRepository<UserAggregate, UserId> userEventSourceRepository;
        public UserCommandsHandler(IEventSourceRepository<UserAggregate, UserId> userEventSourceRepository)
        {
            this.userEventSourceRepository = userEventSourceRepository;
        }
        public async Task Handle(CreateUser command)
        {
            var userId = new UserId(Guid.NewGuid());
            var usrAggr = new UserAggregate(userId);
            usrAggr.FillUserInfo(new UserCreatedV1 { UserId = userId.Value.ToString(), Name = command.Name, LastName = command.LastName, Email = command.Email, NSNumber = command.NSNumber, PublishTime = DateTime.Now  });
            //TODO: Can write a resiliency policy for when the KurrentDb is not available, including a retry and saving the events into a document store or a file.
            await this.userEventSourceRepository.AppendNew(usrAggr);
        }

        public Task Handle(ChangeUserAttributes command)
        {
            throw new NotImplementedException();
        }
    }
}
