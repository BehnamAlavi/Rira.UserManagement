
using Autofac;
using Framework.Application;
using Framework.Core;
using Rira.UserManagement.Application.Contracts.CommandHandlers;


namespace ControlPanel.TechnoOnlineShop.Application;

public class AutofacModuleApp : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(UserCommandsHandler).Assembly).As(type => type.GetInterfaces().Where(intType => intType.IsClosedTypeOf(typeof(ICommandHandler<>)))).InstancePerLifetimeScope();
        
        //For cache warmup which is called inside warmupHostedService
        //.InstancePerLifetimeScope();
        //builder.RegisterAssemblyTypes(typeof(ProductQueryService).Assembly).As(typ => typ.GetInterfaces().Where(ti => ti.IsClosedTypeOf(typeof())));

        //builder.RegisterType<WarmupCacheService>().As<IWarmupCacheService>();
    }
}
