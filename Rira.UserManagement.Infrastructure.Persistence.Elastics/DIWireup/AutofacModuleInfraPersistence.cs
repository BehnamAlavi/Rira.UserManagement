

namespace Rira.UserManagement.Infrastructure.Persistence;

public class AutofacModuleInfraPersistence : Module
{
    protected override void Load(ContainerBuilder builder)
    {

        //builder.RegisterAssemblyTypes(typeof(EventSourceRepository<,>).Assembly).As(typ => typ.GetInterfaces().Where(ti => ti.IsClosedTypeOf(typeof(IEventSourceRepository<,>)))).InstancePerLifetimeScope();//<CategoryRepository>().As<ICategoryRepository>().InstancePerLifetimeScope();
        builder.RegisterGeneric(typeof(EventSourceRepository<,>))
    .As(typeof(IEventSourceRepository<,>))
    .InstancePerLifetimeScope();
        builder.RegisterType<EventStoreDb>().As<IEventStore>().InstancePerLifetimeScope();
        builder.RegisterType<DomainEventProtoMapper>().As<IDomainEventProtoMapper>().InstancePerLifetimeScope();
        builder.RegisterType<AggregateFactory>().As<IAggregateFactory>().InstancePerLifetimeScope();


    }
}
