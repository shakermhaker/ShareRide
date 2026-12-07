using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShareRide.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Infrastructure.Persistence.Configurations
{
    public class ChatConfiguration : BaseEntityConfiguration<Chat>
    {
        // MatchedRide ile ilişkisi MatchedRideConfiguration'da tanımlı.
        // ** şunu demek istiyorum burada chatler sadece matched rideler için oluşacaklar matched ride bittiğinde chatler de silineckler 
        // ** dating app değil sonuçta tekrar aynı kişiye zırt pırt yazamasın diye böyle bir şey yaptım
        protected override void ConfigureEntity(EntityTypeBuilder<Chat> builder) { }
    }
}
