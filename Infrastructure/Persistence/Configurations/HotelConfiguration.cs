using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configuration for the <see cref="Hotel"/> entity mapping to the database.
    /// Defines table name, primary key and column properties.
    /// </summary>
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.HasIndex(h => h.Name)
                .IsUnique();

            // One hotel has many rooms.
            builder.HasMany(h => h.Rooms)
                   .WithOne(r => r.Hotel)
                   .HasForeignKey(r => r.HotelId)
                   .OnDelete(DeleteBehavior.Cascade); // delete rooms if hotel is deleted.
        }
    }
}
