using Autofac;
using KurrentDB.Client;


namespace Rira.UserManagement.Api;

public class AutofacModuleApi : Module
{
    protected override void Load(ContainerBuilder builder)
    {

        // KurrentDB connection string registration
        builder.Register(ctx =>
        {
            var configuration = ctx.Resolve<IConfiguration>();

            var connectionString =
                configuration.GetConnectionString("KurrentDB")
                ?? throw new InvalidOperationException(
                    "KurrentDB connection string is missing.");

            var settings = KurrentDBClientSettings.Create(
                connectionString);

            return new KurrentDBClient(settings);

        })
        .AsSelf()
        .InstancePerLifetimeScope();

    }
}
