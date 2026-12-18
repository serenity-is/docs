# Equipment and Work Orders

In this chapter you create the first two tables, generate their pages, and fill them with sample data.

## Creating the Tables

Add a file named `DefaultDB_20261218_1145_Maintenance.cs` to the `Migrations/DefaultDB` folder:

<a id="maintenance-migration-snippet"></a>
```csharp
using FluentMigrator;

namespace MaintenanceTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261218_1145)]
public class DefaultDB_20261218_1145_Maintenance : AutoReversingMigration
{
    public override void Up()
    {
        Create.Table("Equipment")
            .WithColumn("EquipmentId").AsInt32().IdentityKey(this)
            .WithColumn("Name").AsString(100).NotNullable()
            .WithColumn("SerialNo").AsString(30).NotNullable().Unique()
            .WithColumn("Category").AsInt32().NotNullable()
            .WithColumn("Location").AsString(100).Nullable()
            .WithColumn("PurchaseDate").AsDateTime().Nullable()
            .WithColumn("Photo").AsString(200).Nullable();

        Create.Table("WorkOrders")
            .WithColumn("WorkOrderId").AsInt32().IdentityKey(this)
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Description").AsString(2000).Nullable()
            .WithColumn("EquipmentId").AsInt32().NotNullable()
                .ForeignKey("FK_WorkOrders_EquipmentId", "Equipment", "EquipmentId")
            .WithColumn("Status").AsInt32().NotNullable().WithDefaultValue(1)
            .WithColumn("Priority").AsInt32().NotNullable().WithDefaultValue(2)
            .WithColumn("AssignedUserId").AsInt32().Nullable()
                .ForeignKey("FK_WorkOrders_AssignedUserId", "Users", "UserId")
            .WithColumn("ReportedDate").AsDateTime().NotNullable()
            .WithColumn("DueDate").AsDateTime().Nullable()
            .WithColumn("CompletedDate").AsDateTime().Nullable();
    }
}
```

- `Category`, `Status` and `Priority` are numbers here. The next chapter gives them names with enumerations.
- `AssignedUserId` is the technician, who is a user of the application, so it refers to the `Users` table.

## Adding Sample Data

The next chapters are easier to follow with some records to look at. Add a second migration,
`DefaultDB_20261218_1150_MaintenanceData.cs`, to the same folder:

<a id="maintenance-data-migration-snippet"></a>
```csharp
using FluentMigrator;

namespace MaintenanceTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20261218_1150)]
public class DefaultDB_20261218_1150_MaintenanceData : Migration
{
    public override void Up()
    {
        // categories: 1 = Machine Tool, 2 = Vehicle, 3 = Building, 4 = Lifting
        AddEquipment("CNC Milling Machine", "CNC-2041", 1, "Hall A", 2021);
        AddEquipment("Hydraulic Press", "HPR-0117", 1, "Hall A", 2016);
        AddEquipment("Air Compressor", "CMP-3302", 1, "Hall B", 2019);
        AddEquipment("Forklift", "FLT-0098", 2, "Warehouse", 2018);
        AddEquipment("Delivery Van", "VAN-0451", 2, "Parking Lot", 2022);
        AddEquipment("Rooftop Air Conditioner", "HVC-7710", 3, "Office Building", 2017);
        AddEquipment("Backup Generator", "GEN-5520", 3, "Utility Room", 2015);
        AddEquipment("Overhead Crane", "CRN-0012", 4, "Hall B", 2014);

        // status: 1 = Open, 2 = In Progress, 3 = Waiting for Parts, 4 = Completed
        // priority: 1 = Low, 2 = Normal, 3 = High, 4 = Critical
        // the last numbers are days from today: when it was reported, is due, and was completed
        AddWorkOrder("Spindle makes a grinding noise", 1, 2, 4, -3, 0);
        AddWorkOrder("Coolant is leaking under the machine", 1, 1, 3, -1, 2);
        AddWorkOrder("Pressure drops while pressing", 2, 3, 4, -12, -4);
        AddWorkOrder("Replace the safety light curtain", 2, 1, 3, -2, 5);
        AddWorkOrder("Yearly inspection of the pressure tank", 3, 1, 2, -20, 12);
        AddWorkOrder("Change the oil and the air filter", 3, 4, 2, -40, -30, -32);
        AddWorkOrder("Brakes are weak with a full load", 4, 2, 4, -2, -1);
        AddWorkOrder("Left fork is bent", 4, 4, 3, -35, -28, -25);
        AddWorkOrder("Winter tires", 5, 1, 1, -10, 20);
        AddWorkOrder("Windshield has a crack", 5, 3, 2, -8, 3);
        AddWorkOrder("Meeting room on the 2nd floor is too warm", 6, 1, 2, -6, -1);
        AddWorkOrder("Clean the condenser", 6, 4, 1, -60, -45, -47);
        AddWorkOrder("Monthly test run", 7, 1, 2, -1, 6);
        AddWorkOrder("Battery does not hold its charge", 7, 4, 3, -25, -18, -19);
        AddWorkOrder("Remote control loses its connection", 8, 2, 3, -5, 1);
        AddWorkOrder("Yearly inspection of the steel cable", 8, 1, 2, -15, 30);
    }

    private void AddEquipment(string name, string serialNo, int category, string location, int year)
    {
        Insert.IntoTable("Equipment").Row(new
        {
            Name = name,
            SerialNo = serialNo,
            Category = category,
            Location = location,
            PurchaseDate = new DateTime(year, 3, 15)
        });
    }

    private void AddWorkOrder(string title, int equipmentId, int status, int priority,
        int reported, int due, int? completed = null)
    {
        Insert.IntoTable("WorkOrders").Row(new
        {
            Title = title,
            EquipmentId = equipmentId,
            Status = status,
            Priority = priority,
            ReportedDate = DateTime.Today.AddDays(reported),
            DueDate = DateTime.Today.AddDays(due),
            CompletedDate = completed == null ? (DateTime?)null : DateTime.Today.AddDays(completed.Value)
        });
    }

    public override void Down()
    {
        Delete.FromTable("WorkOrders").AllRows();
        Delete.FromTable("Equipment").AllRows();
    }
}
```

The dates are counted from the day the migration runs, so you have a few overdue work orders whenever you start this tutorial.

Run the application once, so that it runs both migrations, and stop it again.

<video alt="Adding the two migrations, and running them" controls preload="metadata" poster="img/01-equipment-and-work-orders/01a-creating-the-tables-poster.webp" data-scene="img/01-equipment-and-work-orders/01a-creating-the-tables.scene.json">
  <source src="img/01-equipment-and-work-orders/01a-creating-the-tables.mp4" type="video/mp4" />
</video>

## Generating the Pages

Start the code generator in the `MaintenanceTutorial.Web` folder:

```bash
dotnet tool restore
dotnet sergen g
```

Select both `dbo.Equipment` and `dbo.WorkOrders` with the space key, and press Enter. Then answer the questions for each table:

| Question | dbo.Equipment | dbo.WorkOrders |
| --- | --- | --- |
| Module name | `Maintenance` | `Maintenance` |
| Class identifier | `Equipment` | `WorkOrder` |
| Permission key | `Maintenance:General` | `Maintenance:General` |
| What to generate | All | All |

<video alt="Generating the pages of both tables with Sergen" controls preload="metadata" poster="img/01-equipment-and-work-orders/01b-generating-the-pages-poster.webp" data-scene="img/01-equipment-and-work-orders/01b-generating-the-pages.scene.json">
  <source src="img/01-equipment-and-work-orders/01b-generating-the-pages.mp4" type="video/mp4" />
</video>

The identifier of the second table is the singular `WorkOrder`, as a `WorkOrderRow` is one work order.

The permission is a new one, so that you can give it to the technicians in the next chapter, without making them administrators.
The `admin` user has every permission, also the new ones.

Sergen wrote the files to the `Modules/Maintenance` folder. Look at `WorkOrderRow.cs`: it has a property for each column, and
found the two foreign keys, so it also has `EquipmentName` and `AssignedUserUsername`, which come from the other tables.

## Tidying Up the Menu and the Grid

The new pages are at the end of the menu, without icons. Replace the content of `Modules/Maintenance/MaintenanceNavigation.cs`:

<a id="maintenance-navigation-snippet"></a>
```csharp
using Serenity.Navigation;
using MyPages = MaintenanceTutorial.Maintenance.Pages;

[assembly: NavigationMenu(2000, "Maintenance", icon: "fa-wrench")]
[assembly: NavigationLink(2100, "Maintenance/Work Orders", typeof(MyPages.WorkOrderPage), icon: "fa-clipboard")]
[assembly: NavigationLink(2200, "Maintenance/Equipment", typeof(MyPages.EquipmentPage), icon: "fa-cogs")]
```

The title of the page comes from the row. Change the `DisplayText` in `WorkOrderRow.cs` to the plural, and keep the
`InstanceName`, which is for a single one, e.g. in the *New Work Order* button:

```csharp
[DisplayText("Work Orders"), InstanceName("Work Order"), GenerateFields]
```

Sergen adds a column to the grid for every field. Leave out the long ones, and bring the due date forward, in
`WorkOrderColumns.cs`:

<a id="work-order-columns-01-snippet"></a>
```csharp
namespace MaintenanceTutorial.Maintenance.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight, Width(50)]
    public int? WorkOrderId { get; set; }
    [EditLink, Width(260)]
    public string? Title { get; set; }
    [Width(180)]
    public string? EquipmentName { get; set; }
    [SortOrder(1)]
    public DateTime? DueDate { get; set; }
    [Width(140)]
    public int? Status { get; set; }
    public int? Priority { get; set; }
    [Width(130)]
    public string? AssignedUserUsername { get; set; }
    public DateTime? CompletedDate { get; set; }
}
```

`SortOrder` lists the work orders that are due first at the top.

<video alt="Replacing the links of the menu and the columns of the grid" controls preload="metadata" poster="img/01-equipment-and-work-orders/01c-tidying-up-poster.webp" data-scene="img/01-equipment-and-work-orders/01c-tidying-up.scene.json">
  <source src="img/01-equipment-and-work-orders/01c-tidying-up.mp4" type="video/mp4" />
</video>

## Trying It

Run the application, and open *Maintenance / Work Orders*. There are 16 work orders, and a few things you didn't write any code
for:

- The bar above the grid searches and filters, which is the subject of the [third chapter](03-finding-work-orders.md).
- The menu of a column header sorts, groups, pins and filters by the column.
- A click on a title opens the work order in the place of the grid. The arrows at its top go to the previous and the next one, and
  `Ctrl+S` saves it without closing.
- `Ctrl+K` opens the search box of the header. Type *work* to go to the page from anywhere.
- The brush icon in the header changes the theme.

<video alt="Opening work orders, the menu of a column and the themes" controls preload="metadata" poster="img/01-equipment-and-work-orders/01d-trying-the-pages-poster.webp" data-scene="img/01-equipment-and-work-orders/01d-trying-the-pages.scene.json">
  <source src="img/01-equipment-and-work-orders/01d-trying-the-pages.mp4" type="video/mp4" />
</video>

StartSharp turns these on for every page in `Modules/Common/script-init`. The files there belong to your project, so
you can change or remove what you don't need.

The statuses and priorities are still numbers, though, and nobody knows what a priority of 3 is. That comes next:
[Statuses, Technicians and Parts](02-statuses-technicians-and-parts.md).
