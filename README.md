# Setup

This project is a **Hotel Management System** implemented as an **ASP.NET Core Web API** following **Domain-Driven Design (DDD)** principles. The solution follows a **Clean Architecture / API → Service → Repository** pattern, separating concerns between the API layer, application services, domain logic, and persistence. The system uses **Entity Framework Core** for database access and **Mapster** for object mapping.

It supports managing hotels, rooms, and bookings with business rules like room availability, guest capacity, and booking consistency.

## Prerequisites
- Visual Studio 2022 (with .NET 8.0 workload)
- SQL Server Express LocalDB (default with VS 2022)
  - Ensure to select the **SQL Server Express 2019 LocalDB** checkbox under the "_Optional_" section when installing VS 2022.

  **NOTE**: Make sure the NuGet package sources are correctly set up.
  - Go to Tools → NuGet Package Manager → Package Manager Settings → Package Sources.
  - You should see at least these two sources:
    - nuget.org
    - Microsoft Visual Studio Offline Packages

This ensures that all required packages (like EF Core, etc.) can be restored without errors.

## Database Setup
The project uses LocalDB for local development. By default, you can use the standard LocalDB.

### Steps:
- Ensure LocalDB is installed. Visual Studio 2022 typically installs it automatically `(localdb)\MSSQLLocalDB`
- To get the connection string,
  - In Visual Studio: Click **View** → **SQL Server Object Explorer** → Expand **SQL Server** → Right click `(localdb)\MSSQLLocalDB` and check **Properties**.
  - Copy the connection string from the **Properties** section.
- Make sure to set the `Initial Catalog` (database name) in the connection string to something meaningful for your environment.
- Add the copied connection string in the _**appsettings.Development.json**_ file under API project.
- Example
```
{
  "DatabaseSettings": {
    "ConnectionString": "copied string"
  }
}
```
### Apply EF Core migrations
#### Initial Database Setup
  - Navigate to the **Infrastructure** folder and run
  ```bash
  dotnet ef database update --context HotelDbContext
  ```
  This applies the already committed `InitialCreate` migration, creating the database and tables.

  #### Updating the Database Schema
  - When adding new properties or changing tables:
  ```bash
  dotnet ef migrations add <MigrationName> --context HotelDbContext
  dotnet ef database update --context HotelDbContext
  ```
  The first command generates a migration reflecting model changes.
  
  The second command applies it to the database.

## Database Structure
| Table | Description |
| :------------ | :------------ |
| **Hotel** | Stores hotel details (Id, Name) |
| **Room**  | Stores hotel rooms (Id, RoomNumber, RoomTypeId, HotelId) and links to bookings |
| **RoomType** | Stores room categories (Id, Type, Capacity) – e.g., Single, Double, Deluxe |
| **Booking** | Stores bookings (Id, BookingReference, GuestName, NumberOfGuests, RoomId, StartDate, EndDate) |
#### Relationships:
 - A **Hotel** has multiple **Rooms**.
 - A **Room** belongs to a **Hotel** and has a **RoomType**.
 - A **Room** can have multiple **Bookings**, but a booking is for **one room only**.



## Entity Framework Core
- **DbContext**: `HotelDbContext`
- **Repositories** : Implemented for each aggregate root (`Booking`, `Room`, `Hotel`, `RoomType`)
- **Business Rules** : Enforced in domain entities (e.g., `Booking.Create`)
- **Services**: Application layer services handle business operations using repositories
- **DTOs** : All endpoints use DTOs (`BookingResponseDto`, `RoomResponseDto`, `HotelResponseDto`, etc.)
- **Mapping**: Mapster is used to map between domain entities and DTOs


## API Overview
- **Global Exception Handling**: Uses `GlobalExceptionHandlerMiddleware` to handle exceptions consistently (e.g., 404 for not found, 400 for business rule violations, 500 for unexpected errors).
- **Swagger / OpenAPI**: Automatically generated at https://localhost:<PORT>/swagger/index.html
- **Endpoints:**
  - **Hotels** : Get hotel by name, find available rooms
  - **Bookings**: Create booking, get booking by reference
  - **Admin** : Seed/reset database for testing

## Project Requirements Checklist
### Business Rules
 - [x] Hotels have 3 room types: Single, Double, Deluxe
 - [x] Each hotel has 6 rooms
 - [x] A room cannot be double-booked for any given night
 - [x] Guests do not need to change rooms during their stay
 - [x] Booking numbers are unique
 - [x] Room capacity is enforced

### Business Functionality
 - [x] Find a hotel by name: `GET /api/hotels/{name}`
 - [x] Find available rooms between two dates: `GET /api/hotels/available-rooms`
 - [x] Book a room: `POST /api/bookings`
 - [x] Find booking details by booking reference: `GET /api/bookings/{bookingReference}`

### Technical Architecture
 - [x] ASP.NET Core Web API with RESTful endpoints
 - [x] EF Core for persistence and database migrations
 - [x] Clean Architecture / API --> Service --> Repository pattern
 - [x] Domain-Driven Design principles applied
 - [x] Mapster used for DTO mapping
 - [x] Swagger/OpenAPI available for testing
 - [x] Seed and reset functionality for test data
 - [x] No authentication (as per requirements)
 - [ ] Optional: Automated tests (not implemented, per brief this is non-essential)


## Seeding and Resetting Database
- The API exposes endpoints for test data management (no authentication required):
  - **Seed**: Populate the database with default hotels, rooms, and room types
  - **Reset**: Clear all data for re-seeding

## Running the solution
- Set the Api project as **Startup** project. To do this,
  - Right click **Api** project --> Select "_Set as Startup Project_" option.
- Start the project using the **HTTPS** option
- The web page `https://localhost:<PORT>/swagger/index.html` will be opened documenting all the APIs used.
- API testing can be done directly from Swagger UI.
