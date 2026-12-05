using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class Receipt : BaseEntity
    {
        public Guid MatchedRideId { get; private set; }
        public MatchedRide MatchedRide { get; private set; } = default!;

        public Guid UserId { get; private set; }
        public User User { get; private set; } = default!;

        public string FilePath { get; private set; } = default!;

        private Receipt() { }

        internal Receipt(Guid matchedRideId, Guid userId, string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            MatchedRideId = matchedRideId;
            UserId = userId;
            FilePath = filePath;
        }
    }
}
