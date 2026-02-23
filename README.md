# StayUK – Hotel Search & Booking (Demo)

A full-stack **UK hotel search and booking** demo: search by city and dates, view hotels and available rooms, and create reservations. Built with **ASP.NET Core 8**, **Entity Framework Core**, and **SQLite**.

[Repository](https://github.com/isaadeel1/hoteldemosite)

---

## What It Does

- **Search**: Enter a UK city (e.g. London, Manchester, Edinburgh, Birmingham) and check-in/check-out dates.
- **Results**: See hotels with “from” price and available room count; optional date filter for availability.
- **Hotel detail**: View one hotel and its available rooms for your dates.
- **Booking**: Reserve a room (guest name, email, dates); requires sign-in.
- **Admin**: Sign in as admin to view dashboard, all bookings, and room inventory across hotels.

---

## Tech Stack

| Layer | Stack |
|-------|--------|
| **API** | ASP.NET Core 8 Web API, EF Core 8, SQLite, JWT + ASP.NET Core Identity |
| **UI** | ASP.NET Core 8 MVC, Cookie auth, Bootstrap, server-rendered Razor views |
| **Tests** | xUnit, Moq (API and UI unit tests) |

---

## Solution Structure

```
├── README.md
├── WebAPI/
│   └── HotelBookingSystemAPI.Core/          # API project
│       ├── Controllers/                      # Hotels, Rooms, Bookings, Auth
│       ├── DataLayer/                        # DbContext, repositories, migrations, seed
│       ├── DTOs/                             # Request/response DTOs
│       ├── Models/                           # Hotel, Room, Booking, Identity
│       └── Services/                         # HotelService, BookingService
│   └── HotelBookingSystemAPI.Core.Tests/
└── UI/
    └── HotelBookingSystem.Core/             # MVC app
        ├── Controllers/                      # Home, Hotels, Bookings, Admin, Account
        ├── DataLayer/                        # API clients (hotels, bookings, auth)
        ├── Services/                         # HotelService, BookingService
        ├── Models/                           # DTOs for API responses
        └── Views/                            # Razor (search, results, hotel detail, booking)
    └── HotelBookingSystem.Core.Tests/
```

---

## How to Run

**Prerequisites:** .NET 8 SDK.

1. **Clone the repo**
   ```bash
   git clone https://github.com/isaadeel1/hoteldemosite.git
   cd hoteldemosite
   ```

2. **Start the API** (creates SQLite DB, runs migrations, seeds UK hotels)
   ```bash
   dotnet run --project WebAPI/HotelBookingSystemAPI.Core/HotelBookingSystemAPI.Core.csproj
   ```
   - API: **https://localhost:7226**
   - Swagger: **https://localhost:7226/swagger**

3. **Start the UI** (in a second terminal)
   ```bash
   dotnet run --project UI/HotelBookingSystem.Core/HotelBookingSystem.Core.csproj
   ```
   - Site: **https://localhost:7112** (or port in `launchSettings.json`)
   - Config: `UI/HotelBookingSystem.Core/appsettings.json` → `BookingApi:BaseUrl` should point at the API (e.g. `https://localhost:7226`).

4. **Use the app**
   - Open the UI URL → search by city (e.g. **London**) and dates → open a hotel → choose a room → **Reserve** (sign in when prompted).
   - **Admin:** Sign in with `admin@hotel.local` / `Admin123!` to access the admin dashboard and bookings.

---

## Build & Test

From the repo root:

```bash
# Build API and tests
dotnet build WebAPI/HotelBookingSystemAPI.Core/HotelBookingSystemAPI.Core.sln

# Build UI and tests
dotnet build UI/HotelBookingSystem.Core/HotelBookingSystem.Core.sln

# Run API tests
dotnet test WebAPI/HotelBookingSystemAPI.Core.Tests/HotelBookingSystemAPI.Core.Tests.csproj

# Run UI tests
dotnet test UI/HotelBookingSystem.Core.Tests/HotelBookingSystem.Core.Tests.csproj
```

---

## Practices Demonstrated

- **Layered design**: API (controllers → services → repositories → EF); UI (controllers → services → API client). No business logic in controllers; no DB access in the UI.
- **Dependency injection**: All services and repositories registered in `Program.cs` (API and UI).
- **Repository + service pattern**: Data access behind interfaces; business rules in services.
- **EF Core**: SQLite, migrations, seed data, and SQLite-specific handling (e.g. client-side ordering for `decimal`).
- **Auth**: JWT for API (bookings, admin); cookie auth in MVC; admin role for dashboard and room list.
- **API-first**: UI consumes REST endpoints (hotel search, room availability, bookings) with typed DTOs.

---

## API Overview

| Endpoint | Auth | Description |
|----------|------|-------------|
| `GET /api/hotels?city=&checkIn=&checkOut=` | No | Search hotels; optional date filter for availability |
| `GET /api/hotels/{id}` | No | Hotel by id |
| `GET /api/hotels/{id}/rooms?checkIn=&checkOut=` | No | Available rooms for a hotel and date range |
| `GET /api/rooms/{id}` | No | Room by id |
| `GET /api/rooms` | Admin | All rooms (admin) |
| `POST /api/bookings` | JWT | Create booking |
| `GET /api/bookings` | JWT | Current user’s bookings |
| `POST /api/auth/login` | No | Login (returns JWT) |

---

## License

Demo / portfolio use.
