using ShareRide.Domain.Common;
using ShareRide.Domain.Enums;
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
                throw new InvalidOperationException("Eşleşme aktif değil, mesaj gönderilemez.");

            if (!MatchedRide.IsParticipant(senderUserId))
                throw new InvalidOperationException("Bu kullanıcı sohbetin bir tarafı değil.");

            return new Message(Id, senderUserId, content);
        }
    }
}
