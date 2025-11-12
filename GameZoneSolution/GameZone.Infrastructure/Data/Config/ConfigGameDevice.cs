using GameZone.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.Infrastructure.Data.Config
{
    public class ConfigDependent : IEntityTypeConfiguration<GameDevice>
    {
        public void Configure(EntityTypeBuilder<GameDevice> builder)
        {
            // this is a Composite Primary Key
            builder.HasKey(x => new { x.GameId, x.DeviceId }); 

            builder.HasOne(x => x.Device)
                    .WithMany(x => x.GameDevices)
                    .HasForeignKey(x => x.DeviceId);

            builder.HasOne(y => y.Game)
                    .WithMany(y => y.Devices)
                    .HasForeignKey(y => y.GameId);

        }
    }

  
}
