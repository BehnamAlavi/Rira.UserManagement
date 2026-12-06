
using Autofac;
using Rira.UserManagement.Infrastructure.Contracts.Projection.Repositories;
using Rira.UserManagement.Infrastructure.Persistence.Dapper;



namespace Rira.UserManagement.Infrastructure.Persistence.DIWireup;

public class AutofacModuleInfraPersistence : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ProjectionCheckpointRepository>().As<IProjectionCheckpointRepository>().InstancePerLifetimeScope();
        builder.RegisterType<UserWriteRepository>().As<IUserWriteRepository>().InstancePerLifetimeScope();
        builder.RegisterType<UserReadRepository>().As<IUserReadRepository>().InstancePerLifetimeScope();
    }
}
