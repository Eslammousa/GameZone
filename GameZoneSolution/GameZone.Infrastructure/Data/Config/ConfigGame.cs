using GameZone.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.Infrastructure.Data.Config
{
    public class ConfigGame : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Name)
                .HasColumnName("Name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasColumnName("Description")
                .HasMaxLength(2500)
                .IsRequired();

            builder.Property(x => x.Cover)
            .HasColumnType("VARCHAR")
            .HasMaxLength(50)
            .IsRequired();

            // One-to-Many relationship: One Game have one Category , One Category can have many Games
            builder.HasOne(x => x.category)
                .WithMany(c => c.games)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
            ;


        }
    }
}
