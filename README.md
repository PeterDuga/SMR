## Development Notes

**How to run it**
`dotnet run --project src/SMR.Web` (after `dotnet restore`) — or `docker compose up --build` for a fully containerized run. The database schema and seed data are created automatically on first launch, no manual setup step.

**Stack choice and why**
Blazor Server (.NET 8) for a single C# codebase with no separate API/SPA to maintain; EF Core + SQL Server for real relational constraints (FKs, unique indexes) needed to prevent double-booking; MediatR + FluentValidation to keep a clean, independently testable CQRS boundary between UI and business logic; Onion architecture so persistence or UI could be swapped later without touching domain rules.

**What's done / not done / what I'd do with more time**
Done: all four required flows, double-booking prevention at both the application and database level, automatic first-run setup, seed data, and unit tests on every service method. Out of scope by design (per the brief): auth, notifications, reschedule/cancel, recurring bookings, payments, mobile-specific UI. With more time: real per-mechanic free-slot calculation instead of a fixed 15-minute candidate grid, edit/delete in the Admin dashboard (currently add-only), and SignalR-pushed refreshes instead of manual "Refresh" buttons.

**Known bugs / rough edges**
The initial EF Core migration was hand-written without a .NET SDK available to verify it, and didn't apply correctly until regenerated via `dotnet ef migrations add` against a real build — if you ever see "Invalid object name" errors on first run, delete `Migrations/` and regenerate it the same way. There's also a harmless `RZ10012` Razor warning on `StatusBadge` references unless `@using SMR.Web.Components.Shared` is added to `_Imports.razor`.

**AI tool(s) used**
Claude (Anthropic), via the claude.ai chat interface, for the full initial build and for interactive post-build debugging.

**Planning**
Defined the Onion layering and entity/relationship model up front (Garage/Mechanic/ServiceType/RepairStatus/Customer/Reservation + ReservationNote) before generating any code, then built layer by layer in dependency order — Domain → Application → Infrastructure → Web → Tests — reviewing each before moving to the next.

**Prompts used**
Build a small internal scheduling application for our Service, Maintenance & Repair (SMR) team. 
Use senior/enterprise aproach for easy extension and changing modules.
Technology : Blazor Server (.NET 8) - single project or Blazor and REST service

Data
• Use SQL Server localhost (LocalDB or containerised) as the database.
• Use Entity Framework Core for data access (or Dapper if you prefer - your call).
• Apply schema via migrations\startup script - the app should fully set itself up on first run.
• Some seed data so the app is usable on first run (a few mechanics, a few service types, slots).

Use Onion Architecture to separate Presentation,  Application, Domain, Infrastructure
Requirements : 
The Application
The AA SMR team books in customer vehicles for inspections, maintenance, and repair work. Today this is tracked in spreadsheets and shared calendars, which can cause double-bookings, missed jobs, and lost notes between mechanics. You're being asked to build a minimum viable internal tool to replace this process.
Functional Requirements
Customer / booking-agent flow
• View a list of available appointment slots for the next 7 days.
• Filter slots by service type (e.g. Inspection, Service, Repair, Diagnostics)

Book an appointment by providing:
• Customer name
• Customer phone number
• Vehicle registration
• Service type
• Multi-branch / multi-location support
• Notes / description of issue
• Prevent double-booking of the same slot
• See confirmation of the booking with a unique reference number
• If Customer name, phone and Vehicle registration exists use this customer otherwise generate new customer
• Appoitment time is calculated from service type column Duration and table reservation where are end dates calculated from duration. Slots from 08:00 to 17:00 every day.
• Mechanic is selected first free mechanic for free slot

Mechanic flow
• View a list of appointments assigned to them for today and tomorrow
• Open an appointment to see customer details, vehicle, and customer notes
• Add work notes to an appointment (free text, timestamped)
• Update appointment status: Scheduled → In Progress → Completed (or No-Show)
Admin / Shared
• A simple home page showing today's schedule across all mechanics

Objects (base for database)

Mechanic
 Id - int
 IdGarage - Int
 Name - string
 
 Reservations 
  Id - int
  CustomerId - int
  MechanicId - int
  ServiceTyoeId - int
  StartDate - Datetime
  EndDate - DateTime
  Description - string; - visible for customer by saving change to Datetime + MechanicNotes
  MechanicNotes - string; - visible for mechanic by saving change to Datetime + MechanicNotes
  IdStatus - int       

ServiceType
 ID - int
 Name - string
 Duration - int (minutes)
 
 Garage
   Id - int
   Name - string
   Street - string
   Town - string
 
 RepairStatus 
  Id - int
  Name - string - Scheduled → In Progress → Completed
  
  Customer 
   Id - int
   Name - string
   Phone - string
   VehicleRegistration - string
     
 
UI Pages

Mechanic Dashboard
Customer Booking
Admin Dashboard
Home Dashboard  

Application Services

MechanicService
ReservationService
CustomerService
 
 Use MediatR for commands and queries.

Use FluentValidation for command validation.

Prevent double booking using both:
- application validation
- database unique constraint

Run EF migrations automatically on startup.

docker-compose.yml and any required Dockerfiles if Docker used

for every service function create test use xUnit tests with database mockup. Don't create tests for database acess.

Out of scope - These are not required, if you start drifting into them, stop and note them as future work:
• Authentication / login (a dropdown to "act as" a user is fine for initial application)
• Email or SMS notifications
• Rescheduling and cancellation flows
• Recurring appointments
• Payments / invoicing
• Mobile-specific UI