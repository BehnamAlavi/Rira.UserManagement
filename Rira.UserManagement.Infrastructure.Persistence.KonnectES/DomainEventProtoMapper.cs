using Framework.Domain;
using Framework.Infrastructure.Persistence.ES;
using Google.Protobuf;
using Rira.UserManagement.Domain.Contracts.Events.Internal;
using Rira.UserManagement.Infrastructure.Contracts.Protos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Persistence.KurrentDbES
{
    public class DomainEventProtoMapper : IDomainEventProtoMapper
    {
        public DomainEvent Deserialize(string eventType, byte[] data)
        {
            return eventType switch
            {
                nameof(UserCreatedV1) =>
                    DeserializeUserCreatedV1(data),

                nameof(UserNSNumberChangedV1) =>
                    DeserializeUserNSNumberChangedV1(data),

                _ => throw new NotSupportedException(
                    $"Unknown event type: {eventType}")
            };
        }

        private DomainEvent DeserializeUserNSNumberChangedV1(byte[] data)
        {
            var proto = UserNSNumberChangedProtoV1.Parser.ParseFrom(data);

            var userNSNumberChangedV1 = new UserNSNumberChangedV1();
            userNSNumberChangedV1!.UserId = proto.UserId;
            userNSNumberChangedV1!.NewNSNUmber = proto.NewNSNumber;

            return userNSNumberChangedV1;
        }

        private DomainEvent DeserializeUserCreatedV1(byte[] data)
        {
            var proto = UserCreatedProtoV1.Parser.ParseFrom(data);

            var userCreatedV1 = new UserCreatedV1();
            userCreatedV1.UserId = proto.UserId;
            userCreatedV1.Name = proto.Name;
            userCreatedV1.LastName = proto.LastName;
            userCreatedV1.Email = proto.Email;
            userCreatedV1.NSNumber = proto.NSNumber;

            return userCreatedV1;
        }

        public (string EventType, byte[] Data) Serialize(DomainEvent domainEvent)
        {
            return domainEvent switch
            {
                UserCreatedV1 e =>
                    (
                    
                        nameof(UserCreatedV1),
                        new UserCreatedProtoV1
                        {
                            UserId = e.UserId,
                            Name = e.Name,
                            LastName = e.LastName,
                            Email = e.Email,
                            NSNumber = e.NSNumber
                        }.ToByteArray()
                    ),

                UserNSNumberChangedV1 e =>
                    (
                        nameof(UserNSNumberChangedV1),
                        new UserNSNumberChangedProtoV1
                        {
                            UserId = e.UserId,
                            NewNSNumber = e.NewNSNUmber
                        }.ToByteArray()
                    ),

                _ => throw new NotSupportedException(
                    $"Unsupported domain event: {domainEvent.GetType().Name}")
            };
        }
    }
}
