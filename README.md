# Appointment Booking System (.NET 6 API)

REST API for doctor appointment booking using:
- .NET 6 Minimal API
- SQL Server Stored Procedures
- ADO.NET (`Microsoft.Data.SqlClient`)
- JWT Authentication with role-based authorization

## Roles
- `Admin`: add/delete doctors, create slots
- `User`: book appointments
- `Doctor`: view schedule

## Project Structure
- `Common/` shared auth, database, middleware, exceptions, models
- `Features/Auth/` login repository/service/endpoints
- `Features/Doctors/` doctor management + doctor schedule
- `Features/Slots/` slot creation
- `Features/Appointments/` appointment booking
- `Database/` SQL schema + stored procedures + seed data
- `Postman/` postman collection

## Setup
1. Run SQL script:
   - `Database/appointment-booking.sql`
2. Update connection string and JWT settings in:
   - `appsettings.json`
   - `appsettings.Development.json`
3. Restore & run:
   - `dotnet restore`
   - `dotnet run`

## Swagger
- URL: `https://localhost:<port>/swagger`
- Use `POST /api/auth/login` to get token.
- Click `Authorize` and use `Bearer <token>`.

## API Endpoints
- `POST /api/auth/login` (Anonymous)
- `POST /api/users` (`Admin`) - create `User` or `Doctor` login
- `GET /api/doctors` (Any authenticated role)
- `POST /api/doctors` (`Admin`)
- `DELETE /api/doctors/{id}` (`Admin`)
- `POST /api/slots` (`Admin`)
- `POST /api/appointments/book` (`User`)
- `GET /api/doctors/{doctorId}/schedule` (`Doctor` or `Admin`)

## Notes
- Seed data keeps only `admin` with password `123456` for quick testing.
- `User` and `Doctor` login accounts should be created via `POST /api/users` by admin.
- API accepts both BCrypt hash and plain text in verifier.
- For production, store only BCrypt hashes and rotate JWT secret key.

## Postman
Import:
- `Postman/AppointmentBookingSystem.postman_collection.json`
