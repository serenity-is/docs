# Work Log Module

The work log module keeps the hours your team spends on projects, and invoices them to customers. You can use it as it is, or as
a sample for a module of your own. It is in the *Work Log* menu.

## Logging Time

The *Work Logs* page has a record for each piece of work, with its project, tasks, description, and start and end dates.

- The **start** button of a row starts a new work log now, for the same project and tasks. It asks first when you already have an open one.
- The **stop** button of an open work log ends it now. Both buttons round the time to five minutes.
- The **clone** button opens a new work log for the same project and employee.

The page shows the last 30 days at first, and has filters, groups and totals as the
other grids do, e.g. the hours of each project.

## Projects and Prices

The *Setup* menu has the employees, customers, projects, prices and currencies. An employee is linked to a user, and you can only log time for
yourself when there is an employee record for your user.

The hourly price of a work log comes from the first one of these that has a value:

1. the price of the employee for the project,
2. the price of the employee for the customer,
3. the hourly rate of the project,
4. the hourly rate of the customer.

The price is copied to the work log. When you change a rate later, the old work logs keep theirs. To use the new rates for them, check
them and click the recalculate button in the toolbar.

## Invoices

Check the work logs of a customer, and assign them to an invoice with the button in the toolbar. The invoice shows its work logs in its
own dialog. An invoice can only have the work logs of one customer.

The module doesn't create the invoice document or send it.

## Permissions

| Permission | What it gives |
| --- | --- |
| `WorkLog:Employee` | Logging time, and editing projects. Employees only see their own work logs. |
| `WorkLog:Management` | The work logs of everybody, and changing the customers, employees, prices and invoices. |
| `WorkLog:Pricing` | Seeing the prices, amounts and invoices. |
| `WorkLog:Lookups` | Seeing the names of the projects, customers and employees in the lists of the forms. |

## Removing the Module

The module is in the `Serenity.Pro.Apps` package, together with the [Meeting module](meeting-module.md). To only use the other one, turn the
work log off in `appsettings.json`:

```json
"FeatureToggles": {
  "WorkLog": false
}
```

Its pages, services and permissions are then not available, and its tables are not created in a new database. If you need neither of them, remove
the package reference from the project file of your application. Existing tables and their data are not deleted in either case.

Its tables, whose names start with `wlog_`, use the `ProWorkLog` connection key, which is the same database as the other
StartSharp modules by default.

## See Also

- [Meeting Module](meeting-module.md)
- [Organization & Contacts Module](organization-contacts-module.md)
