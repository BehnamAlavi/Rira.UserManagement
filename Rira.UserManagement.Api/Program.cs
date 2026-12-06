using Autofac;
using Autofac.Extensions.DependencyInjection;
using KurrentDB.Client;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Rira.UserManagement.Api;
using Rira.UserManagement.Api.ProjectionJob;
using Rira.UserManagement.Application.DIWireup;
using Rira.UserManagement.Infrastructure.Persistence;
using Rira.UserManagement.Infrastructure.Persistence.DIWireup;
using Rira.UserManagement.Infrastructure.Persistence.KurrentDbES;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// ConfigureContainer gives you a strongly-typed ContainerBuilder.
// This is called AFTER ConfigureServices, so registrations here
// override those from ConfigureServices.
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new AutofacModuleApi());
    containerBuilder.RegisterModule(new AutofacModuleApp());
    containerBuilder.RegisterModule(new AutofacModuleInfra());
    containerBuilder.RegisterModule(new AutofacModuleInfraPersistence());

});

builder.Services.AddDbContext<UserMngReadModelDbContext>(options =>
{
    var connectionString =
        builder.Configuration.GetConnectionString("SqlServerUserBC")
        ?? throw new InvalidOperationException(
            "Connection string 'SqlServerUserBC' was not found.");

    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(
        builder.Configuration.GetConnectionString("SqlServerUserBC")));


//builder.Services.AddHostedService<ProjectionJobHostable>();


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
