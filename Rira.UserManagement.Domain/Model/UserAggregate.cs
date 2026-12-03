using Framework.Domain;
using Rira.UserManagement.Domain.Contracts.Events.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Domain.Model
{
    public class UserAggregate : AggregateRoot<UserId>
    {
        public string FirstName { get; private set; }

        public string LastName { get; private set; }

        public string NSNumber { get; private set; }
        

        public UserAggregate(UserId userId):base(userId)
        {
        }

        public override void Apply(DomainEvent domainEvent)
        {
            base.Apply(domainEvent);
            Then((dynamic)domainEvent);
        }

        private void Then(UserCreatedV1 userCreated)
        {
            throw new NotImplementedException();
        }

        private void Then(UserNSNumberChangedV1 userNSNumberChanged)
        {
            throw new NotImplementedException();
        }
    }
}
