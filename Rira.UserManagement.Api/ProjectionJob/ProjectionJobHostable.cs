using Rira.UserManagement.Infrastructure.Contracts.Projection.ProjectionReader;

namespace Rira.UserManagement.Api.ProjectionJob
{
    public class ProjectionJobHostable : IHostedService
    {
        private readonly IProjectionReaderService projectionReaderService;
        public ProjectionJobHostable(IProjectionReaderService projectionReaderService)
        {
            this.projectionReaderService = projectionReaderService;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await this.projectionReaderService.ReadAndPublish();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
