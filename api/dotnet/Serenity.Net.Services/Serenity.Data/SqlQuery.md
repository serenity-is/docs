# SqlQuery class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

SQL query string builder that supports SELECT statements with paging, joins, unions, grouping, ordering, and sub queries.

```csharp
public class SqlQuery : QueryWithParams, IFilterableQuery, IGetExpressionByName, ISqlQuery, 
    ISqlQueryExtensible
```

## Public Members

| name | description |
| --- | --- |
| [SqlQuery](SqlQuery/SqlQuery.md)() | Creates a new SqlQuery instance. |
| [CountRecords](SqlQuery/CountRecords.md) { get; set; } | Gets/sets the flag to get the total record count when paging is used by SKIP/TAKE. A secondary query without SKIP/TAKE is generated to get total record count, when this property is true. |
| [Text](SqlQuery/Text.md) { get; } | Gets current query text. |
| [ClearOrderBy](SqlQuery/ClearOrderBy.md)() | Removes the ORDER BY expressions. |
| [ClearSelect](SqlQuery/ClearSelect.md)() | Removes the selected columns, e.g. to select others from the same sources, filters and joins. |
| [Clone](SqlQuery/Clone.md)() | Creates a clone of the query. |
| [Dialect](SqlQuery/Dialect.md)(…) | Sets the dialect (SQL server type / version) for query. |
| [Distinct](SqlQuery/Distinct.md)(…) | Sets DISTINCT flag. |
| [EnsureJoin](SqlQuery/EnsureJoin.md)(…) | Ensures the join. |
| [EnsureJoinsInExpression](SqlQuery/EnsureJoinsInExpression.md)(…) | Ensures the joins in expression. For this to work, into row must provide a list of joins and their expressions. |
| [ForJson](SqlQuery/ForJson.md)(…) | Adds a FOR JSON statement to the query. |
| [ForXml](SqlQuery/ForXml.md)(…) | Adds a FOR XML statement to the query. |
| [From](SqlQuery/From.md)(…) | Adds a table to the FROM statement. When it is called more than once, puts a comma between table names (cross join) (4 methods) |
| [FullTextSearchJoin](SqlQuery/FullTextSearchJoin.md)(…) | Creates the required join for full text search in MSSQL. |
| [GroupBy](SqlQuery/GroupBy.md)(…) | Adds a field name or an SQL expression to the GROUP BY clause. (2 methods) |
| [Having](SqlQuery/Having.md)(…) | Adds an SQL expression to the GROUP BY clause. |
| [InnerJoin](SqlQuery/InnerJoin.md)(…) | Adds an inner join to the query. |
| [Join](SqlQuery/Join.md)(…) | Joins the specified join. |
| [LeftJoin](SqlQuery/LeftJoin.md)(…) | Adds a LEFT JOIN to the query. (2 methods) |
| [OmitParens](SqlQuery/OmitParens.md)(…) | Sets the omit parens flag, e.g. to exclude parens. Parens are normally only included for sub queries. |
| [OrderBy](SqlQuery/OrderBy.md)(…) | Adds a field name or an SQL expression to the ORDER BY clause. (2 methods) |
| [OrderByFirst](SqlQuery/OrderByFirst.md)(…) | Inserts a field name or an SQL expression to the start of ORDER BY clause. |
| [PageByKey](SqlQuery/PageByKey.md)(…) | Sets the expression of a unique key, so that a page of the query may be read in two steps in the same statement: the keys of the page first, and the columns of only the records with these keys after. Otherwise some databases read the joined tables also for all the records that are skipped or sorted. |
| [RightJoin](SqlQuery/RightJoin.md)(…) | Adds a right join to the query. (2 methods) |
| [Select](SqlQuery/Select.md)(…) | Adds a field name or an SQL expression to the SELECT statement. (6 methods) |
| [SelectMany](SqlQuery/SelectMany.md)(…) | Adds field names or SQL expressions to the SELECT statement. |
| [Skip](SqlQuery/Skip.md)() | Gets current SKIP value. |
| [Skip](SqlQuery/Skip.md)(…) | Sets SKIP value. Used for paging. |
| [SubQuery](SqlQuery/SubQuery.md)() | Creates a new query that shares parameter storage and dialect with this query tree. |
| [Take](SqlQuery/Take.md)() | Gets TAKE/TOP value. |
| [Take](SqlQuery/Take.md)(…) | Sets TAKE/TOP value. Used for paging. |
| override [ToString](SqlQuery/ToString.md)() | Formats SQL Query as string. If paging is used and skip requested, multiple queries might be created one after each other. |
| [Union](SqlQuery/Union.md)(…) | Adds a union to query with the specified union type. |
| [Where](SqlQuery/Where.md)(…) | Adds a criteria to the WHERE clause. |
| static [ToString](SqlQuery/ToString.md)(…) | Formats SQL Query as string. If the query counts the records, the count query is in the same string, after a semicolon, or after a line with `---` if the dialect doesn't have [`MultipleResultsets`](./ISqlDialect/MultipleResultsets.md). Don't split the string to run them separately, as the query may contain such a line; use the overload with the count query for that. (2 methods) |
| class [Column](SqlQuery.Column.md) | Holds information about a column in SELECT clause. |

## See Also

* class [QueryWithParams](./QueryWithParams.md)
* interface [IFilterableQuery](./IFilterableQuery.md)
* interface [IGetExpressionByName](./IGetExpressionByName.md)
* interface [ISqlQuery](./ISqlQuery.md)
* interface [ISqlQueryExtensible](./ISqlQueryExtensible.md)
* **Source:** *[SqlQuery.cs](https://github.com/serenity-is/Serenity/blob/61fb9157a52d9008152d2ccd29b1dce41c513259/src/services/Data/FluentSql/SqlQuery.cs)*