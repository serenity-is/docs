# ReportAttribute.SchedulePermission property

Gets or sets the permission a user needs to schedule the report, e.g. to be sent by email, where the application has such a feature, like the scheduled reports of StartSharp. It is besides the permission to run the report, and the general one to schedule reports. Null, the default, means that no other permission is needed.

```csharp
public string? SchedulePermission { get; set; }
```

## See Also

* class [ReportAttribute](../ReportAttribute.md)