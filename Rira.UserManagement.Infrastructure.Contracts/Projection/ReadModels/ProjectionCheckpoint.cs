using Framework.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels
{
    public class ProjectionCheckpoint 
    {
        public int Id { get; set; }
        public string ProjectionName { get; set; } = null!;
        public ulong CommitPosition { get; set; }
        public ulong PreparePosition { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
