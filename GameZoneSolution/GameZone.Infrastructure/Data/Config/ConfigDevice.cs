using GameZone.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.Infrastructure.Data.Config
{
    public class ConfigDevice : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.HasKey(x => x.Id); 
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Name)
                .HasColumnName("Name")
               .HasColumnType("VARCHAR")
               .HasMaxLength(50)
               .IsRequired();

            builder.Property(x => x.Icon)
                .HasColumnName("Icon")
                .HasColumnType("VARCHAR")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasData(SeedData.LoadDevices());

        }
    }
}
