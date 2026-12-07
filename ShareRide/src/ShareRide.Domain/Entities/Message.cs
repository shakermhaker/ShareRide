using ShareRide.Domain.Common;
using ShareRide.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class Message : BaseEntity
    {
        public const int MaxLength = 1000;

        public Guid ChatId { get; private set; }
        public Chat Chat { get; private set; } = default!;

        public Guid SenderUserId { get; private set; }
        public User SenderUser { get; private set; } = default!;

        public string Content { get; private set; } = default!;

        private Message() { }

        internal Message(Guid chatId, Guid senderUserId, string content)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(content);

            content = content.Trim();
            if (content.Length > MaxLength)
                throw new DomainException(DomainErrors.Message.TooLong);

            ChatId = chatId;
            SenderUserId = senderUserId;
            Content = content;
        }
    }
}
