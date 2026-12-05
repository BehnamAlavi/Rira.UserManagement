
using Autofac;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;



namespace Rira.UserManagement.Infrastructure.Persistence.DIWireup;

public class AutofacModuleInfraPersistence : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ProjectionCheckpointRepository>().As<IProjectionCheckpointRepository>().InstancePerLifetimeScope();
        builder.RegisterType<UserWriteRepository>().As<IUserWriteRepository>().InstancePerLifetimeScope();
    }
}
