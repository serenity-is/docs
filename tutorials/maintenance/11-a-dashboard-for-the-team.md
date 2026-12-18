# A Dashboard for the Team

How many work orders are open, and who has too many of them? In this chapter you answer that with a dashboard, which you design in the
browser.

> Dashboards are in the **Enterprise** edition of StartSharp. With another edition, skip this chapter. The next one doesn't
> depend on it.

## Opening the Data

A dashboard can't read anything from your database until you allow it. Set the `DataSources` section in `appsettings.json`:

```json
"DataSources": {
  "SqlDataConnector": {
    "ConnectionKeys": {
      "Default": {
        "Permission": "Maintenance:General",
        "Entities": {
          "Permission": "Maintenance:General",
          "DefaultModule": "Maintenance"
        }
      }
    }
  }
}
```

`Entities` allows queries over the rows of the application, with their permissions. Queries over the tables themselves stay off.

<video alt="The DataSources section of appsettings.json allows the connection and the rows" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11a-opening-the-data-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11a-opening-the-data.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11a-opening-the-data.mp4" type="video/mp4" />
</video>

Restart the application, and create a connection for it:

1. Open *Dashboards / Management / Connections*, and click **New Connection**.
2. Enter `Maintenance` as the name. The code is filled in by itself.
3. Select *SQL Database* as the connector type, and *Default* as the connection key.
4. Click **Save**.

## The Dataset

A dataset is a query that the widgets read from. Open *Dashboards / Management / Datasets*, and click **New Dataset**:

1. Enter `Open Work Orders` as the name.
2. Select *Maintenance:General* as the permission, so that the technicians can see the data.
3. Select *Entity Query* as the source type, and *Maintenance* as the connection.
4. Enter this query:

```sql
SELECT
    w.WorkOrderId,
    w.Title,
    w.EquipmentName,
    w.DueDate,
    COALESCE(w.AssignedUserDisplayName, 'Nobody') AS Technician,
    CASE w.Status
        WHEN 1 THEN 'Open'
        WHEN 2 THEN 'In Progress'
        WHEN 3 THEN 'Waiting for Parts'
    END AS Status,
    CASE WHEN w.DueDate < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS Overdue
FROM WorkOrder w
WHERE w.Status <> 4
```

It looks like SQL, but it reads from the rows: `WorkOrder` is the class `WorkOrderRow`, so its joined fields, like `EquipmentName`, are
there without a join. The numbers are the values of `WorkOrderStatus`, where 4 is *Completed*.

Click **Preview**. It saves the dataset, and shows its rows. Close the preview and the dataset.

<video alt="A connection, then a dataset with the query of the open work orders, and its preview" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11b-the-connection-and-the-dataset-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11b-the-connection-and-the-dataset.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11b-the-connection-and-the-dataset.mp4" type="video/mp4" />
</video>

## The Dashboard

Open *Dashboards / All Dashboards*, and click **New dashboard**. Enter `Maintenance` as the name, and click **Create**. The empty dashboard
opens, ready to be designed.

Click **Add Widget** for each of these. All of them use the dataset *Open Work Orders*:

| Widget | Options |
| --- | --- |
| **Number** | Value Column: *WorkOrderId*, Aggregate: *Count*, Caption: `Open work orders` |
| **Number** | Value Column: *Overdue*, Aggregate: *Sum*, Caption: `Overdue` |
| **Chart** | Title: `By Status`, Chart Type: *Doughnut*, Label Column: *Status*, Aggregate: *Count* |
| **Chart** | Title: `By Technician`, Chart Type: *Bar*, Label Column: *Technician*, Aggregate: *Count*, *Horizontal* checked |
| **Table** | Title: `Overdue Work Orders`, Filter: `Overdue = 1` |

The charts need a series too. Click **Add Series** in their options, select *WorkOrderId* as the column, and enter `Work orders` as the
title.

<video alt="A new dashboard, and a Number widget with the count of the open work orders" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11c-a-dashboard-with-a-number-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11c-a-dashboard-with-a-number.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11c-a-dashboard-with-a-number.mp4" type="video/mp4" />
</video>

Drag a widget by its title to move it, and by its corner to resize it. Then click **Save** at the top of the dashboard.

<video alt="The doughnut chart of the statuses with its series, then the other widgets, and the saved dashboard" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11d-adding-a-chart-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11d-adding-a-chart.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11d-adding-a-chart.mp4" type="video/mp4" />
</video>

## Who Sees It, and Where

A new dashboard is only for the users who can manage dashboards. To change that, click **Edit layout**, and then the gear at the top:

1. On the **General** tab, select *Maintenance:General* as the permission.
2. On the **Navigation** tab, enter `Maintenance` as the path, and `Overview` as the title. This puts it in the *Maintenance* menu.
3. On the **Filters** tab, click **Add Filter**, enter `Status` as the key and the title, and click **OK**.
4. Click **Save** in the dialog.

<video alt="The permission, the place in the menu and the Status filter of the dashboard" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11e-who-sees-it-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11e-who-sees-it.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11e-who-sees-it.mp4" type="video/mp4" />
</video>

## Clicking a Chart

The dashboard now has a *Status* box at the top, but it doesn't do anything. Let the chart fill it, and the other widgets use it. Open the
options of these widgets with the gears in their titles:

- **By Status**: select *Set a Filter* as **On Click**, and *Status* as the filter to set.
- **By Technician**: enter `Status = @Status` as the filter.
- **Overdue Work Orders**: change the filter to `Overdue = 1 AND Status = @Status`. Select *Open a Dialog* as **On Click**, *WorkOrderId* as
  the value column, and *MaintenanceTutorial.Maintenance.WorkOrderDialog* as the dialog.

The dialog is in the list because of `LazyLoadInclude`, from chapter 6.

Save the dashboard, and click *In Progress* in the doughnut. The other chart and the table now only have the work orders in progress.
Click it again to see all of them: a condition whose filter is empty is left out. Click a row of the table, and the work order opens
over the dashboard.

<video alt="A click on the doughnut filters the other widgets, and a click on a row opens its work order" controls preload="metadata" poster="img/11-a-dashboard-for-the-team/11f-clicking-a-chart-poster.webp" data-scene="img/11-a-dashboard-for-the-team/11f-clicking-a-chart.scene.json">
  <source src="img/11-a-dashboard-for-the-team/11f-clicking-a-chart.mp4" type="video/mp4" />
</video>

Impersonate Kevin to see that *Overview* is in his menu too, without the button to edit it.

[Dashboards](../../startsharp/features/dashboards.md) has the other widgets, filters and data sources.

Next: [Asking the Assistant](12-asking-the-assistant.md).
