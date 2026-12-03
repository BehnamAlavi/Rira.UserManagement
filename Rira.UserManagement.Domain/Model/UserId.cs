using Framework.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Domain.Model
{
    //[AggRef(Name="UserAggregate")]
    public class UserId : Id<int>
    {
        public UserId(int id):base(id)
        {
        }
    }
}
