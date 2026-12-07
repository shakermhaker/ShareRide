using ShareRide.Domain.Common;
using ShareRide.Domain.Enums;
using ShareRide.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class Chat : BaseEntity
    {
        public Guid MatchedRideId { get; private set; }
        public MatchedRide MatchedRide { get; private set; } = default!;

        private Chat() { }

        internal Chat(Guid matchedRideId)
        {
            MatchedRideId = matchedRideId;
        }

        public Message SendMessage(Guid senderUserId, string content)
        {
            if (MatchedRide.Status != MatchedRideStatus.Active)
                throw new DomainException(DomainErrors.MatchedRide.NotActive);

            if (!MatchedRide.IsParticipant(senderUserId))
                throw new DomainException(DomainErrors.MatchedRide.NotParticipant);

            return new Message(Id, senderUserId, content);
        }
    }
}
