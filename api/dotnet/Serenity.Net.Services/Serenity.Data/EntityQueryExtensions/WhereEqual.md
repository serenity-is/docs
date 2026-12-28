# EntityQueryExtensions.WhereEqual&lt;T&gt; method (1 of 2)

Adds all field values in a row to the where clause with equality operator and auto named parameters (field name prefixed with '@'). An assigned field with a null value matches no record, use the overload with emitIsNull to find the records without a value.

```csharp
public static T WhereEqual<T>(this T self, IRow row)
    where T : IFilterableQuery
```

| parameter | description |
| --- | --- |
| self | The query to add the where clause to. |
| row | The row with modified field values to be added to the where clause (key row). Must be in TrackAssignments mode, or an exception is raised. |

## Return Value

The object itself.

## See Also

* interface [IRow](../IRow.md)
* interface [IFilterableQuery](../IFilterableQuery.md)
* class [EntityQueryExtensions](../EntityQueryExtensions.md)

---

# EntityQueryExtensions.WhereEqual&lt;T&gt; method (2 of 2)

Adds all field values in a row to the where clause with equality operator and auto named parameters (field name prefixed with '@').

```csharp
public static T WhereEqual<T>(this T self, IRow row, bool emitIsNull)
    where T : IFilterableQuery
```

| parameter | description |
| --- | --- |
| self | The query to add the where clause to. |
| row | The row with modified field values to be added to the where clause (key row). Must be in TrackAssignments mode, or an exception is raised. |
| emitIsNull | When true, an IS NULL filter is emitted for the assigned fields with a null value. When false, they produce a plain equality against NULL that never matches. |

## Return Value

The object itself.

## See Also

* interface [IRow](../IRow.md)
* interface [IFilterableQuery](../IFilterableQuery.md)
* class [EntityQueryExtensions](../EntityQueryExtensions.md)