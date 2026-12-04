using Autofac;
using Autofac.Extensions.DependencyInjection;
using KurrentDB.Client;
using Rira.UserManagement.Api;
using Rira.UserManagement.Application.DIWireup;
using Rira.UserManagement.Infrastructure.Persistence.KurrentDbES;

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

});


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
