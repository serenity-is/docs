# SqlQuery.ToString method (1 of 3)

Formats SQL Query as string. If paging is used and skip requested, multiple queries might be created one after each other.

```csharp
public override string ToString()
```

## Return Value

Formatted SELECT statement.

## See Also

* class [SqlQuery](../SqlQuery.md)

---

# SqlQuery.ToString method (2 of 3)

Formats SQL Query as string. If the query counts the records, the count query is in the same string, after a semicolon, or after a line with `---` if the dialect doesn't have [`MultipleResultsets`](../ISqlDialect/MultipleResultsets.md). Don't split the string to run them separately, as the query may contain such a line; use the overload with the count query for that.

```csharp
public static string ToString(ISqlQuery query, ISqlDialect dialect)
```

| parameter | description |
| --- | --- |
| query | The query to format. |
| dialect | The target dialect. |

## Return Value

Formatted SELECT statement.

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | query is null. |

## See Also

* interface [ISqlQuery](../ISqlQuery.md)
* interface [ISqlDialect](../ISqlDialect.md)
* class [SqlQuery](../SqlQuery.md)

---

# SqlQuery.ToString method (3 of 3)

Formats SQL Query and its count query as separate strings.

```csharp
public static string ToString(ISqlQuery query, ISqlDialect dialect, out string? countQuery)
```

| parameter | description |
| --- | --- |
| query | The query to format. |
| dialect | The target dialect. |
| countQuery | The query that returns the number of records, if [`CountRecords`](../ISqlQuery/CountRecords.md) is true, otherwise null. |

## Return Value

Formatted SELECT statement, without the count query.

## Exceptions

| exception | condition |
| --- | --- |
| ArgumentNullException | query is null. |

## See Also

* interface [ISqlQuery](../ISqlQuery.md)
* interface [ISqlDialect](../ISqlDialect.md)
* class [SqlQuery](../SqlQuery.md)