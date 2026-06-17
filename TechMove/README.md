# TechMove Logistics Management System

This is an ASP.NET Core MVC web application developed for my IT project. The system allows users to manage a list of corporate clients, view their service agreements, and track specific service requests logged under those contracts. The assignment focuses on handling multi-level database relationships, working with an external currency exchange API, and saving uploaded files securely on the server.

## Features Implemented

1. Search and Filter Form
A search form is placed at the top of the home page so users can filter the client records. It allows filtering by contract start and end dates or by selecting a specific contract status like Active, Draft, or Suspended. It uses a custom ContractFilterViewModel to pass these search values from the web UI to the Home controller logic.

2. Client and Contract Relationships
The home page dashboard handles one-to-many database relationships. It uses nested loops in the Razor view to loop through each client, display the contracts tied to that client, and then show all individual service requests logged under each contract.

3. External API and Fallback Logic
The system connects to an external exchange rate API using an ICurrencyExchangeService to pull the latest USD to ZAR rates. This is used to calculate costs based on regional settings. To make sure the application does not crash if the internet disconnects or the API is down, a try-catch block handles the connection exception and defaults the exchange rate safely to 18.45 ZAR.

4. Database Column Mapping and File Handling
The existing SQL database table used a column named Document, but the C# model uses DocumentPath. I added a Column data annotation attribute in the ServiceRequest model to bridge this gap so Entity Framework Core can read the data. For file uploads, the system restricts attachments to PDF format, renames the files with a unique Guid to avoid overwrites, and stores them in the wwwroot/uploads directory.

## Tools Used

* Framework: .NET Core 8.0 / 9.0 ASP.NET Core MVC
* Database: Microsoft SQL Server and Entity Framework Core
* Front End: Bootstrap 5 and Bootstrap Icons

## Setup and Installation

1. Clone the project from the repository
git clone https://github.com/Nkosikhulani/TechMove
cd TechMove

2. Configure the database connection string
Open AppDbContext.cs and ensure the local server connection string points correctly to your local SQL instance:
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TechMoveGLMS;Trusted_Connection=True;");

3. Apply database migrations
Open the terminal or Package Manager Console and run the EF Core commands to set up the local tables:
dotnet ef migrations add InitialLogisticsSchema
dotnet ef database update

4. Build and run the web application
dotnet build
dotnet run

Once running, you can access the site using the local port address provided in your command terminal.

## Core Folder Structure

* /Controllers - Holds HomeController and ServiceRequestController for routing, filters, and file downloads.
* /Models - Contains entity files like Client.cs, Contract.cs, and ServiceRequest.cs along with data validations.
* /Views - Contains the front-end Razor layout pages including Home/Index.cshtml.
* /wwwroot - Stores the static styles, icons, and the local folder for uploaded PDF attachments.