using Autofac;
using Framework.Application;
using Framework.Core.Events;
using Framework.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Rira.UserManagement.Application.EventBus
{
    public class AutofacInMemEventBus : IDomainEventBus
    {
        private readonly ILifetimeScope lifetimeScope;
        public AutofacInMemEventBus(ILifetimeScope lifetimeScope)
        {
            this.lifetimeScope = lifetimeScope;
        }
        public async Task Publish<T>(T domainEvent) where T : IDomainEvent
        {
            var concreteHandler = lifetimeScope.Resolve<IDomainEventHandler<T>>();
            await concreteHandler.Handle(domainEvent);
        }
    }
}
