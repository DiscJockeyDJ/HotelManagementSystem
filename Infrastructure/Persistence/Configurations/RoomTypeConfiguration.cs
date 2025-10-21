using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configuration for the <see cref="RoomType"/> entity mapping to the database.
    /// Defines table name, primary key and column properties.
    /// </summary>
    public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<RoomType> builder)
        {
            builder.HasKey(rt => rt.Id);

            builder.Property(rt => rt.Type)
                   .IsRequired()
                   .HasConversion<string>() // Store enum as string
                   .HasMaxLength(20);

            builder.Property(rt => rt.Capacity)
                   .IsRequired();

            // One room type has many rooms.
            builder.HasMany(rt => rt.Rooms)
                   .WithOne(r => r.RoomType)
                   .HasForeignKey(r => r.RoomTypeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
