using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels
{
    public sealed class UserReadModel
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string NationalCode { get; set; } = "";
        public long LastProcessedVersion { get; set; }
    }
}
