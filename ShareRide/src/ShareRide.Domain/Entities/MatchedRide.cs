using ShareRide.Domain.Common;
using ShareRide.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class MatchedRide : BaseEntity
    {
        private readonly List<Receipt> _receipts = new();

        public Guid Ride1Id { get; private set; }
        public Ride Ride1 { get; private set; } = default!;

        public Guid Ride2Id { get; private set; }
        public Ride Ride2 { get; private set; } = default!;

        public MatchedRideStatus Status { get; private set; }

        public Guid? CancelledByUserId { get; private set; }
        public User? CancelledByUser { get; private set; }

        public DateTime? CompletedAt { get; private set; }
        public DateTime? CancelledAt { get; private set; }

        public Chat Chat { get; private set; } = default!;
        public IReadOnlyCollection<Receipt> Receipts => _receipts;
        public static readonly TimeSpan ReceiptCorrectionWindow = TimeSpan.FromHours(24);

        private MatchedRide() { }

        public MatchedRide(Ride ride1, Ride ride2)
        {
            ArgumentNullException.ThrowIfNull(ride1);
            ArgumentNullException.ThrowIfNull(ride2);

            if (ride1.Id == ride2.Id)
                throw new ArgumentException("Bir talep kendisiyle eşleşemez.");

            if (ride1.UserId == ride2.UserId)
                throw new ArgumentException("Bir kullanıcı kendi talebiyle eşleşemez.");

            ride1.MarkAsMatched();
            ride2.MarkAsMatched();

            Ride1 = ride1;
            Ride1Id = ride1.Id;
            Ride2 = ride2;
            Ride2Id = ride2.Id;
            Status = MatchedRideStatus.Active;

            Chat = new Chat(Id); // Eşleşmeyle birlikte sohbet de açılır.
        }

        public bool IsParticipant(Guid userId) =>
            Ride1.UserId == userId || Ride2.UserId == userId;

        public void Cancel(Guid cancelledByUserId)
        {
            if (Status != MatchedRideStatus.Active)
                throw new InvalidOperationException("Sadece aktif bir eşleşme iptal edilebilir.");

            Ride cancelling, other;
            if (cancelledByUserId == Ride1.UserId)
                (cancelling, other) = (Ride1, Ride2);
            else if (cancelledByUserId == Ride2.UserId)
                (cancelling, other) = (Ride2, Ride1);
            else
                throw new InvalidOperationException("Bu kullanıcı eşleşmenin bir tarafı değil.");

            cancelling.Cancel();
            other.ReturnToSearching();

            Status = MatchedRideStatus.Cancelled;
            CancelledByUserId = cancelledByUserId;
            CancelledAt = DateTime.UtcNow;
        }

        public Receipt AddReceipt(Guid userId, string filePath)
        {

            if (!IsParticipant(userId))
                throw new InvalidOperationException("Bu kullanıcı eşleşmenin bir tarafı değil.");

            var current = _receipts.SingleOrDefault(r => r.UserId == userId && !r.IsDeleted);

            switch (Status)
            {
                case MatchedRideStatus.Active:
                    break;

                case MatchedRideStatus.Completed:
                    // Tamamlanmış eşleşmede sadece mevcut dekont değiştirilebilir.
                    if (current is null)
                        throw new InvalidOperationException("Değiştirilecek bir dekont yok.");

                    if (DateTime.UtcNow > CompletedAt!.Value + ReceiptCorrectionWindow)
                        throw new InvalidOperationException("Dekont değiştirme süresi doldu.");
                    break;

                default:
                    throw new InvalidOperationException("İptal edilmiş bir eşleşmeye dekont eklenemez.");
            }

            current?.SoftDelete();

            var receipt = new Receipt(Id, userId, filePath);
            _receipts.Add(receipt);

            if (Status == MatchedRideStatus.Active
                && HasValidReceipt(Ride1.UserId)
                && HasValidReceipt(Ride2.UserId))
                Complete();

            return receipt;
        }

        private bool HasValidReceipt(Guid userId) =>
            _receipts.Any(r => r.UserId == userId && !r.IsDeleted);

        private void Complete()
        {
            Ride1.Complete();
            Ride2.Complete();

            Status = MatchedRideStatus.Completed;
            CompletedAt = DateTime.UtcNow;
        }
    }
}
