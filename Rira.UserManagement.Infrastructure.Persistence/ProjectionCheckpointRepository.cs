using Microsoft.EntityFrameworkCore;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Persistence;

public class ProjectionCheckpointRepository : IProjectionCheckpointRepository
{

    private readonly UserMngReadModelDbContext _userMngReadModelDbContext;
    public ProjectionCheckpointRepository(UserMngReadModelDbContext userMngReadModelDbContext)
    {
        _userMngReadModelDbContext = userMngReadModelDbContext;
    }
    public async Task AddOrUpdateAsync(ProjectionCheckpoint checkpoint)
    {
        await _userMngReadModelDbContext.AddAsync(checkpoint).ConfigureAwait(false);
    }

    public async Task<ProjectionCheckpoint> GetCheckpointAsync()
    {
       return await _userMngReadModelDbContext.ProjectionCheckpoints.FirstOrDefaultAsync().ConfigureAwait(false);
    }
}
