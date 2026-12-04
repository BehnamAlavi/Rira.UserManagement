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


        public UserAggregate(UserId userId) : base(userId)
        {
        }

        public override void Apply(DomainEvent domainEvent)
        {
            base.Apply(domainEvent);
            Then((dynamic)domainEvent);
        }

        //TODO: It can be devided into multiple methods.
        public void FillUserInfo(DomainEvent domainEvent)
        {
            //Check possible invariants by calling methods.
            Causes(domainEvent);
        }

        private void Then(UserCreatedV1 userCreated)
        {
            this.FirstName = userCreated.Name;
            this.LastName = userCreated.LastName;
            this.NSNumber = userCreated.NSNumber;
        }

        private void Then(UserNSNumberChangedV1 userNSNumberChanged)
        {
            this.NSNumber = userNSNumberChanged.NewNSNUmber;
        }
    }
}
