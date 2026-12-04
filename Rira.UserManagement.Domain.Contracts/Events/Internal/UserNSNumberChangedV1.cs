using Framework.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Domain.Contracts.Events.Internal
{
    public class UserNSNumberChangedV1 : DomainEvent
    {
        public string UserId { get; set; }

        public string NewNSNUmber { get; set; }
    }
}
