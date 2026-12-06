using Framework.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application.Contracts.Commands
{
    public class FindUserBy : IQuery
    {
        public string? Id { get; set; }

        public string? FName { get; set; }

        public string? LName { get; set; }

        public string? Email { get; set; }

        public string? NSNumber { get; set; }


    }
}
