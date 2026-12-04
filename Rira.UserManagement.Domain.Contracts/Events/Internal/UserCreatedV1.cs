using Framework.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Domain.Contracts.Events.Internal
{
    public class UserCreatedV1 : DomainEvent
    {
        public string UserId { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string NSNumber { get; set; }
    }
}
