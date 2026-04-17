using Conecti.Common;
using Conecti.Cqrs.Events;
using Conecti.Data;
using Conecti.Data.Nhibernate;
using Microsoft.Extensions.Configuration;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Infrastructure.EventsBus
{
    public class EventBusRepository<T> : NHibernateRepository<T> where T : class, new()
    {
        private readonly IServiceProvider serviceProvider;

        public EventBusRepository(IConfiguration configuration, IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) : base(configuration, sessionManager)
        {
            Throw.ArgumentIsNull(serviceProvider);

            this.serviceProvider = serviceProvider;
        }

        protected override async Task UpdateAsync<P>(P instance, bool autoFlush = true)
        {
            await base.UpdateAsync(instance, autoFlush);

            if (instance is IDomainEventRoot)
                await PublishEvents(instance as IDomainEventRoot);
        }

        protected override async Task<object> AddAsync<P>(P instance, bool autoFlush = true)
        {
            using (var unitOfWork = UnitOfWorkFactory.Get(true))
            {
                try
                {
                    var result = await base.AddAsync(instance, autoFlush);

                    if (instance is IDomainEventRoot)
                        await PublishEvents(instance as IDomainEventRoot);

                    return result;
                }
                catch (Exception ex)
                {
                    throw;
                }
                finally
                {
                    unitOfWork.Complete();
                }
            }
        }

        protected async Task PublishEvents(IDomainEventRoot aggregate)
        {
            var bus = GetBus();
            var uncommitedEvents = aggregate.GetUncommittedEvents();
            var events = new List<IDomainEvent>();

            foreach (var @event in uncommitedEvents)
                events.Add(@event);

            aggregate.ClearUncommittedEvents();

            foreach (var @event in events)
                await bus.PublishAsync(@event);

        }

        private IEventBus GetBus()
        {
            return serviceProvider.GetService(typeof(IEventBus)) as IEventBus;
        }
    }
}
