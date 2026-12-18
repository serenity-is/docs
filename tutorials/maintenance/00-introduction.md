# Tutorial: Equipment Maintenance

In this tutorial you build an application for a maintenance team. It keeps the machines, vehicles and building equipment of a
company, and the work orders for their repairs: who reported what, who fixes it, until when, and with which parts.

> This tutorial needs **StartSharp**. Most of what it shows is not in the free Serene template. If you use Serene, follow the
> [Movie Database](../movies/00-introduction.md) tutorial instead.

The [Movie Database](../movies/00-introduction.md) tutorial explains migrations, code generation, and the row, columns and form
classes step by step. This one goes through them quickly, and spends its time on what StartSharp adds. You can follow it without
the other one, but go back to it when a basic step is not clear.

## What You Will Build

| Table | What it keeps |
| --- | --- |
| **Equipment** | The machines: name, serial number, category, location, purchase date and photo |
| **Work Orders** | The jobs: what is wrong, with which equipment, the status, priority, dates and the technician |
| **Work Order Parts** | The parts used for a job, with their quantities and prices |

The technicians don't need a table. They are users of the application, so they can sign in and see the work that is assigned to
them.

## Chapters

1. [Equipment and Work Orders](01-equipment-and-work-orders.md): the tables, the generated pages, and some sample data
2. [Statuses, Technicians and Parts](02-statuses-technicians-and-parts.md): names instead of numbers, a role for the technicians,
   and parts that are edited right in the dialog
3. [Finding Work Orders](03-finding-work-orders.md): queries like `status != completed and due_date < today`
4. [Seeing More in the Grid](04-seeing-more-in-the-grid.md): rows that expand, and a card about the equipment
5. [Acting on Work Orders](05-acting-on-work-orders.md): a menu on the rows, and assigning many work orders at once
6. [Searching Everywhere](06-searching-everywhere.md): finding a machine by its serial number from any page
7. [Notes and Mentions](07-notes-and-mentions.md): conversations in the work orders
8. [Telling the Technician](08-telling-the-technician.md): a notification for the work that is assigned to you
9. [The History of a Work Order](09-history-of-a-work-order.md): who changed what, and when
10. [Reminding of Overdue Work](10-reminding-of-overdue-work.md): a background job that sends emails
11. [A Dashboard for the Team](11-a-dashboard-for-the-team.md): charts and numbers, designed in the browser (Enterprise)
12. [Asking the Assistant](12-asking-the-assistant.md): questions in plain words (Business or above)

## Creating the Project

You need the .NET SDK, Node.js and SQL Server or LocalDB, see [Getting Started](../../getting_started/README.md). Install the
StartSharp templates if you don't have them yet:

```bash
dotnet new install Serenity.Pro.Templates
```

> The templates come from the package source of serenity.is. If the command can't find them, see
> [Installing Serene with DotNet New](../../getting_started/installing_serene_with_dotnet_new.md).

Then create a project named `MaintenanceTutorial`:

```bash
dotnet new startsharp -n MaintenanceTutorial -dm false -ec false -mt false -wl false -dx false
```

The options leave out the modules that this tutorial doesn't use, which keeps the menu short:

| Option | Leaves out |
| --- | --- |
| `-dm` | The demo modules, e.g. Northwind |
| `-ec` | The email client |
| `-mt`, `-wl` | The Meeting and Work Log modules |
| `-dx` | Data Explorer |

The OpenID server and client stay, although this tutorial doesn't use them. They do nothing until you turn them on in the
`OpenIdSettings` section of `appsettings.json`, and you need them later for a mobile application, or to let people sign in with their
Google or Microsoft accounts (Business or above).

In Visual Studio, select the *StartSharp* template in *Create a New Project*, and clear the checkboxes of the modules in the table.

<video alt="Creating the project in Visual Studio" controls preload="metadata" poster="img/00-introduction/00-introduction-poster.webp" data-scene="img/00-introduction/00-introduction.scene.json">
  <source src="img/00-introduction/00-introduction.mp4" type="video/mp4" />
</video>

## Running It for the First Time

Go to the `MaintenanceTutorial.Web` folder, and run the project:

```bash
cd MaintenanceTutorial/MaintenanceTutorial.Web
dotnet run
```

The first build also installs the npm packages, so it takes a little longer. The application creates its database,
`MaintenanceTutorial_Default_v1`, when it starts. Its connection string is in `appsettings.json`, and uses LocalDB. Change the
`Server` there if you have another SQL Server.

Open the address in the console, and sign in as `admin` with the password `serenity`.

There is not much to see yet: a dashboard with sample content, and the *Administration* pages. The next chapter adds the
first pages of our own.

![The home page of the new application](img/00-introduction/00-first-run.webp)
