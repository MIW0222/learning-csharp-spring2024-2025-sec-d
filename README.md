# TeamFlow

A Windows desktop application for managing teams, tasks and group discussions, developed with C# and SQL Server as C# programming coursework at American International University-Bangladesh (AIUB), during Spring 2024–2025 (Section D).

## Project Overview

TeamFlow gives a team one place to work. Users create or join groups, discuss through posts and comments, assign tasks with deadlines, and follow their pending work from a personal dashboard.

## Features

- **Accounts:** Registration, login, profile editing and account deletion.
- **Groups:** Create groups, browse existing ones and send join requests.
- **Group Roles:** Group Creator, Group Leader and General Member, each with different permissions.
- **Tasks:** Assign tasks with a description, deadline and priority (Low, Medium, High). Track status as Initial, In-Progress or Completed.
- **Discussions:** Create, edit and delete posts and comments inside a group.
- **Dashboard:** Pending task count, joined group count, user rating and recent notifications.
- **Reporting:** Report tasks, posts, comments or groups. Reports are saved to the database.
- **Supervisor View:** Lets a supervisor account view users, groups and posts.

## Technology Stack

- **Language:** C# (.NET Framework 4.7.2)
- **Interface:** Windows Forms with Guna.UI2
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET (`SqlClient`)

## Project Structure

All paths are inside `TeamFlow_V6/`.

- `TeamFlow.sln`: Visual Studio solution file.
- `TeamFlow/DataAccess.cs`: Database connection and shared query methods.
- `TeamFlow/login.cs`, `register.cs`: Sign-in and sign-up.
- `TeamFlow/dashboard.cs`: Main window and navigation.
- `TeamFlow/*_View.cs`: Main screens (dashboard, groups, pending tasks).
- `TeamFlow/*Card.cs`: Reusable cards for groups, posts and tasks.
- `TeamFlow/Resources/`: Icons and images.

## Running Locally

1. Clone the repository.
2. Open `TeamFlow_V6/TeamFlow.sln` in Visual Studio with the .NET desktop development workload.
3. Restore the NuGet packages.
4. In SQL Server, run `schema.sql` to create the `TeamFlow` database.
5. In `TeamFlow/DataAccess.cs`, change `Data Source` in the connection string to your SQL Server name.
6. Build and run the project.

To enable the Supervisor View, set `isSupervisor` to `1` for your user in the `users` table.

## Known Limitations

- SQL queries are built by joining strings, so the app is open to SQL injection.
- Passwords are stored as plain text.
- The connection string is hardcoded.

## Project Status

Developed as an academic project for learning purposes. It is not intended for production use.
