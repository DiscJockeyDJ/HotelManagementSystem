using Domain.Entities;
using Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// DbContext for the Hotel Management.
    /// Handles the database connection and entity mapping.
    /// </summary>
    /// <param name="options">The options to configure the DbContext.</param>
    public class HotelDbContext(DbContextOptions<HotelDbContext> options)
        : DbContext(options)
    {
        /// <summary>
        /// The <see cref="Booking"/> entities in the database. Represents the "Booking" table.
        /// </summary>
        public virtual DbSet<Booking> Bookings { get; set; }

        /// <summary>
        /// The <see cref="Hotel"/> entities in the database. Represents the "Hotel" table.
        /// </summary>
        public virtual DbSet<Hotel> Hotels { get; set; }

        /// <summary>
        /// The <see cref="Room"/> entities in the database. Represents the "Room" table.
        /// </summary>
        public virtual DbSet<Room> Rooms { get; set; }

        /// <summary>
        /// The <see cref="RoomType"/> entities in the database. Represents the "RoomType" table.
        /// </summary>
        public virtual DbSet<RoomType> RoomTypes { get; set; }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new BookingConfiguration());
            modelBuilder.ApplyConfiguration(new HotelConfiguration());
            modelBuilder.ApplyConfiguration(new RoomConfiguration());
            modelBuilder.ApplyConfiguration(new RoomTypeConfiguration());
        }
    }
}
