
using Autofac;
using Framework.Application;
using Framework.Core;
using Framework.Core.Events;
using Framework.Domain;
using Rira.UserManagement.Application.CommandBus;
using Rira.UserManagement.Application.Contracts.CommandHandlers;
using Rira.UserManagement.Application.Contracts.Commands;
using Rira.UserManagement.Application.Contracts.Queries;
using Rira.UserManagement.Application.Contracts.QueryHandlers;
using Rira.UserManagement.Application.EventBus;
using Rira.UserManagement.Domain.Contracts.Events.Internal;


namespace Rira.UserManagement.Application.DIWireup;

public class AutofacModuleApp : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(UserCommandsHandler).Assembly).As(type => type.GetInterfaces().Where(intType => intType.IsClosedTypeOf(typeof(ICommandHandler<>)))).InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(typeof(UserProjectionHandler).Assembly).As(type => type.GetInterfaces().Where(intType => intType.IsClosedTypeOf(typeof(IDomainEventHandler<>)))).InstancePerLifetimeScope();
        builder.RegisterAssemblyTypes(typeof(UserQueryHandler).Assembly).As(type => type.GetInterfaces().Where(intType => intType.IsClosedTypeOf(typeof(IQueryHandler<,>)))).InstancePerLifetimeScope();

        //IQueryHandler<FindUserBy, FindUserByQResult>

        //
        //builder.RegisterType<UserProjectionHandler>().As<IDomainEventHandler<UserCreatedV1> >().InstancePerLifetimeScope();

        builder.RegisterType<AutofacAppCommandBus>().As<ICommandBus>().InstancePerLifetimeScope();
        builder.RegisterType<AutofacInMemEventBus>().As<IDomainEventBus>().InstancePerLifetimeScope();
    }
}
