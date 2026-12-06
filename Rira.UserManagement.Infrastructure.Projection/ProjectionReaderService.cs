using Autofac;
using Autofac.Core.Lifetime;
using Framework.Domain;
using Framework.Infrastructure.Persistence.ES;
using KurrentDB.Client;
using Microsoft.EntityFrameworkCore;
using Rira.UserManagement.Domain.Contracts.Events.Internal;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ProjectionReader;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using Rira.UserManagement.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Rira.UserManagement.Infrastructure.Projection
{
    public class ProjectionReaderService : IProjectionReaderService
    {
        private readonly ILifetimeScope _lifetimeScope;
        private readonly KurrentDBClient _kurrentDBClient;
        private readonly IDomainEventProtoMapper _domainEventProtoMapper;
        private readonly IDomainEventHandler<UserCreatedV1> domainEventHandler;

        public ProjectionReaderService(ILifetimeScope lifetimeScope, KurrentDBClient kurrentDBClient, IDomainEventProtoMapper domainEventProtoMapper)
        {
            _lifetimeScope = lifetimeScope;
            _kurrentDBClient = kurrentDBClient;
            _domainEventProtoMapper = domainEventProtoMapper;
        }

        public async Task ReadAndPublish()
        {
            using var scope = _lifetimeScope.BeginLifetimeScope();

            var projectionCheckpointRepository = scope.Resolve<IProjectionCheckpointRepository>();
            var eventBus = scope.Resolve<IDomainEventBus>();
            var unitOfWork = scope.Resolve<UserMngReadModelDbContext>();

            var checkpoint = await projectionCheckpointRepository.GetCheckpointAsync();

            var position = checkpoint is null
                ? Position.Start
                : new Position(
                    checkpoint.CommitPosition,
                    checkpoint.PreparePosition);

            // Read all events forward from the checkpoint.
            var events = _kurrentDBClient.ReadAllAsync(
                Direction.Forwards,
                position);


            await foreach (var resolvedEvent in events)
            {

                await using var transaction = await unitOfWork.Database.BeginTransactionAsync();

                try
                {

                    var eventRecord = resolvedEvent.OriginalEvent;

                    // Ignore KurrentDB system events.
                    if (eventRecord.EventType.StartsWith("$"))
                        continue;

                    if (resolvedEvent.OriginalPosition is not { } eventPosition)
                        continue;

                    // Skip events already processed.
                    if (checkpoint is not null &&
                        (eventPosition.CommitPosition < checkpoint.CommitPosition ||
                        (eventPosition.CommitPosition == checkpoint.CommitPosition && eventPosition.PreparePosition <= checkpoint.PreparePosition)))
                    {
                        continue;
                    }

                    DomainEvent domainEvent = null;

                    try
                    {
                        domainEvent = _domainEventProtoMapper.Deserialize(
                            eventRecord.EventType,
                            eventRecord.Data.ToArray());
                    }
                    catch (NotSupportedException)
                    {
                        // Event is not relevant to this projection.
                        continue;
                    }


                    // Publish event using the same lifetime scope.
                    await eventBus.Publish((dynamic)domainEvent);

                    // Save checkpoint after successful processing.
                    //if (resolvedEvent.OriginalPosition is { } eventPosition)
                    {
                        await projectionCheckpointRepository.AddOrUpdateAsync(new ProjectionCheckpoint { ProjectionName="user_proj", UpdatedAt= DateTime.Now, CommitPosition = eventPosition.CommitPosition, PreparePosition = eventPosition.PreparePosition });
                    }

                    await unitOfWork.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                   
                }
            }
        }

    }

}
