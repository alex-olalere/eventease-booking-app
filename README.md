# EventEase – Event & Venue Booking Web App

EventEase is an ASP.NET Core MVC web application for booking specialists who manage venues, events and bookings. It prevents double bookings, filters venues by availability and stores venue and event images in Azure Blob Storage.

> Built by **Alex Olalere** as the CLDV6211 (Cloud Development) portfolio project for the Bachelor of Computer and Information Sciences in Application Development (Emeris / The IIE), 2026.

![.NET](https://img.shields.io/badge/.NET-10-512BD4) ![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-239120) ![Azure](https://img.shields.io/badge/Azure-Blob%20Storage-0078D4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)

## Features

- **Venues:** create, edit and delete venues with name, location, capacity and image; filter by available or currently booked
- **Events:** create, edit and delete events with type, description, dates and image
- **Bookings:** link an event to a venue for a date range; the app blocks a booking if the venue is already booked for that time
- **Safe deletes:** a venue with active bookings cannot be deleted
- **Booking search:** search bookings and filter by event type and date range
- **Image storage:** images upload to Azure Blob Storage instead of the web server

## Tech stack

| Area | Technology |
| --- | --- |
| Web | ASP.NET Core MVC (.NET 10), Razor views, Bootstrap |
| Data | Entity Framework Core, SQL Server |
| Cloud | Azure Blob Storage; deployed to Azure App Service |

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or Azure SQL)
- An Azure Storage account, or [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) locally

### Configure connection strings
No connection strings are stored in this repository. Add them with user secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>"
dotnet user-secrets set "ConnectionStrings:BlobStorage" "<your Azure Storage connection string, or UseDevelopmentStorage=true>"
```

### Run
Create the database with EF Core migrations, then start the app:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

## Project structure

```
Controllers/   Venue, Event, Booking, BookingList, Home
Data/          ApplicationDbContext (EF Core)
Models/        Venue, Event, EventType, Booking, BookingAgent, Booking_list
Services/      AzureBlobService (image upload to Blob Storage)
Views/         Razor views for each controller
wwwroot/       CSS, JavaScript and client libraries
```

## Acknowledgements

- UI/UX design and front-end styling were assisted by Claude (Anthropic).
- ViewBag usage for drop-down menus adapted from Stack Overflow (Aniket Inge): https://stackoverflow.com/a/14985891
- Edit logic and Blob Storage image upload adapted from Stack Overflow (silvachathura): https://stackoverflow.com/q/58168515
- Code structure and layout guided by lecturer Farshida Wania, Emeris.

## Contact

**Alex Olalere** · [LinkedIn](https://www.linkedin.com/in/alex-olalere-626974360) · olalerealex92@gmail.com
