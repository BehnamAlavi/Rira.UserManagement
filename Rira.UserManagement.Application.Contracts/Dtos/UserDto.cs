using Framework.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application.Contracts.Dtos
{
    public class UserDto : IDTO
    {
        public string? UserId { get; set; }

        public string? Name { get; set; }

        public string? LastName { get; set; }

        public string? SSN { get; set; }

        public string? Email { get; set; }
    }
}
