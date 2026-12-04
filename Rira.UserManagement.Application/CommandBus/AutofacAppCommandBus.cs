using Autofac;
using Framework.Application;
using Framework.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Application.CommandBus
{
    public class AutofacAppCommandBus : ICommandBus
    {
        private readonly ILifetimeScope lifetimeScope;
        public AutofacAppCommandBus(ILifetimeScope lifetimeScope)
        {
            this.lifetimeScope = lifetimeScope;
        }

        public async Task Dispatch<T>(T command) where T : Framework.Core.ICommand
        {
            var concreteHandler = lifetimeScope.Resolve<ICommandHandler<T>>();
            await concreteHandler.Handle(command).ConfigureAwait(false);
        }
    }
}
