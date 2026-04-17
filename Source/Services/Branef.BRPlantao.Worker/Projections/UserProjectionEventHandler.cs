using Conecti.Cqrs.Events;
using Conecti.Data;
using Branef.BRPlantao.Contracts.Users.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Worker.Projections
{
    public class UserProjectionEventHandler : IEventHandler<UserCreatedIntegrationEvent>,
                                              IEventHandler<UserAddedAddressIntegrationEvent>
    {
        private readonly IRepository<UserModel> repository;

        public UserProjectionEventHandler(IRepository<UserModel> repository)
        {
            this.repository = repository;
        }

        public async Task HandleAsync(UserCreatedIntegrationEvent @event)
        {
            await repository.AddAsync(new UserModel()
            {
                Id = @event.AggregateId,
                Name = @event.Name
            });
        }

        public async Task HandleAsync(UserAddedAddressIntegrationEvent @event)
        {
            if (@event.AddressIsPrincipal)
            {
                var userInfo = await repository.GetAsyncById(@event.AggregateId);
                if (userInfo != null)
                {
                    userInfo.AddressId = @event.AddressId;
                    userInfo.AddressStreet = @event.AddressStreet;
                    userInfo.AddressNumber = @event.AddressNumber;
                    userInfo.AddressComplement = @event.AddressComplement;
                    userInfo.AddressNeighborhood = @event.AddressNeighborhood;
                    userInfo.AddressCityName = @event.AddressCityName;
                    userInfo.AddressStateName = @event.AddressStateName;
                    userInfo.AddressZipCode = @event.AddressZipCode;

                    await repository.UpdateAsync(userInfo);
                }
            }
        }
    }

    public class UserModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int? AddressId { get; set; }
        public string AddressStreet { get; set; }
        public string AddressNeighborhood { get; set; }
        public string AddressNumber { get; set; }
        public string AddressComplement { get; set; }
        public string AddressCityName { get; set; }
        public string AddressStateName { get; set; }
        public string AddressZipCode { get; set; }
    }
}
