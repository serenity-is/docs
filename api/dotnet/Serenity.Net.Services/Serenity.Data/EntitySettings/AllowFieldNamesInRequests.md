# EntitySettings.AllowFieldNamesInRequests property

Gets or sets whether requests can give a field by its column or field name, e.g. `customer_name`, even if it has a property, e.g. `CustomerName`. It is for the criteria, equality filters, sort orders, distinct fields and the quick search field of the list requests, and for the rows that are read from JSON. Default is false, so only the property name is accepted for such fields. Turn it on for an application that has stored criteria, reports or scripts with column names.

```csharp
public static bool AllowFieldNamesInRequests { get; set; }
```

## Remarks

The permissions and flags of the field are checked in both cases, but your own code that compares the names in a request with property names would not recognize a column name. This should only be set on application start. Use [`SetLocalAllowFieldNamesInRequests`](./SetLocalAllowFieldNamesInRequests.md) for unit tests.

## See Also

* class [EntitySettings](../EntitySettings.md)