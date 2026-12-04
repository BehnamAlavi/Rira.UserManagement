using Framework.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Domain.Model
{
    //[AggRef(Name="UserAggregate")]
    public class UserId : Id<Guid>
    {
        public UserId(Guid id):base(id)
        {
        }
    }
}
