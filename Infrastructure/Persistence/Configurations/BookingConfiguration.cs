using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configuration for the <see cref="Booking"/> entity mapping to the database.
    /// Defines table name, primary key and column properties.
    /// </summary>
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BookingReference)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(b => b.GuestName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(b => b.NumberOfGuests)
                .IsRequired();

            builder.Property(b => b.StartDate)
                .IsRequired();

            builder.Property(b => b.EndDate)
                   .IsRequired();

            // One booking belongs to one room.
            builder.HasOne(b => b.Room)
                   .WithMany(r => r.Bookings)
                   .HasForeignKey(b => b.RoomId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Unique BookingReference
            builder.HasIndex(b => b.BookingReference)
                   .IsUnique();
        }
    }
}
