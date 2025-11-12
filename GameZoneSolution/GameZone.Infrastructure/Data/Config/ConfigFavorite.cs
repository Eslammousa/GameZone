using GameZone.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace GameZone.Infrastructure.Data.Config
{
    public class ConfigFavorite : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.HasKey(f => new { f.UserId, f.GameId });

            //  one user have many favorites
            builder.HasOne(f => f.User)
            .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

           // One game have many favorites
            builder.HasOne(f => f.Game)
            .WithMany(g => g.Favorites)
                .HasForeignKey(f => f.GameId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
