using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories
{
    public interface IProjectionCheckpointRepository 
    {
        Task AddOrUpdateAsync(ProjectionCheckpoint checkpoint);

        Task<ProjectionCheckpoint> GetCheckpointAsync();
    }
}
