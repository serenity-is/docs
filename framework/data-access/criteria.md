# Criteria Objects

When you are creating dynamic SQL for SELECT, UPDATE, or DELETE, you might have to write complex where-statements.

Building these statements using string concatenation is possible but it is tedious to avoid syntax errors and opens your code to SQL injection attacks.

Using parameters might solve SQL injection problems but it involves too much manual work to add parameters.

Luckily, Serenity has a criteria system that helps you build parameterized queries with a syntax similar to the `LINQ` expression trees. 

Serenity criteria are implemented by utilizing operator overloading features of C#, unlike LINQ which uses expression trees.

Let's write a basic SQL WHERE statement as a string first:

```cs
new SqlQuery()
    .From("MyTable")
    .Select("Name")
    .Where("Month > 5 AND Year < 2015 AND Name LIKE N'%a%'")
```

and the same statement using criteria objects:

```cs
new SqlQuery()
    .From("MyTable")
    .Select("Name")
    .Where(
        new Criteria("Month") > 5 &
        new Criteria("Year") < 4 &
        new Criteria("Name").Contains("a")
```

It looks a bit longer, but it uses parameters

```sql
SELECT 
    Name
FROM
    MyTable
WHERE
    Month > @p1 AND
    Year < @p2 AND
    Name LIKE N'%a%'
```

and you could write it with the intelli-sense support if you had an entity:

```cs
var m = MyTableRow.Fields;
new SqlQuery()
    .From(m)
    .Select(m.Name)
    .Where(
        m.Month > 5 &
        m.Year < 4 &
        m.Name.Contains("a")
```

Here we didn't have to use *new Criteria()* because field objects also have the operator overloads that build criteria.

## BaseCriteria Object

BaseCriteria is the base class for all types of criteria objects. 

It has overloads for several C# operators, including `>`, `<`, `&`, `|` that can be used to build complex criteria using C# expressions.

BaseCriteria doesn't have a constructor of itself
so you need to create one of the objects that derive from it. The `Criteria` class is the most common one that you might use.

## Criteria Class

The `Criteria` class is a simple object that contains an SQL expression as a string, which is usually a field name. 

```cs
new Criteria("MyField")
```

It can also contain an SQL expression (though not recommended this way)

```cs
new Criteria("a + b")
```

This parameter is not syntax checked, so it is possible to build a criterion with an invalid or dangerous expression:

```cs
new Criteria("Some invalid expression()///''^')
```

## IMPORTANT WARNING!

Never pass a user-provided string to one of the Criteria constructors. It is VERY DANGEROUS as it would open your code to SQL-Injection attacks! This includes using the user-provided string in a string concatenation operation and passing it.

The `user-provided string` here includes anything entered on a client-side form, in addition to any parameters that are sent to one of your API/actions/services via JSON, XML, query-string, form, request-body, etc.

https://en.wikipedia.org/wiki/SQL_injection

## AND (&) Operator

It is possible to AND two criteria objects with C# `&` operator:

```
new Criteria("Field1 > 5") &
new Criteria("Field2 < 4")
````

It is also possible to use the short-circuit `&&` operator here.

This creates a new criteria object (BinaryCriteria) with the operator (`AND`) and a reference to these two criteria. It doesn't modify the original criteria objects.

> BinaryCriteria is similar to BinaryExpression in expression trees

Its SQL output would be:

```sql
Field1 > 5 AND Field2 < 4
```

It is also possible to use C# &= operator:

```cs
BaseCriteria c = new Criteria("Field1 > 5)";
c &= new Criteria("Field2 < 4")
```

BaseCriteria is the base class for all criteria object types. If we used *Criteria c = ...* in the first line, we would have a compile-time error on the second line as the `&` operator returns a BinaryCriteria object, which is not assignable to a Criteria object.

## OR (|) Operator

This is similar to the `AND` operator, though it uses `OR`.

```cs
new Criteria("Field1 > 5") |
new Criteria("Field2 < 4")
````

```sql
Field1 > 5 OR Field2 < 4
```

## Comparison Operators (>, >=, <, <=, ==, !=)

The most of C# comparison operators are overloaded, so you can use them as is with criteria.

```cs
new Criteria("Field1") == new Criteria("1") &
new Criteria("Field2") != new Criteria("2") &
new Criteria("Field3") > new Criteria("3") &
new Criteria("Field4") >= new Criteria("4") &
new Criteria("Field5") < new Criteria("5") &
new Criteria("Field6") <= new Criteria("6")
```

```sql
Field1 == 1 AND
Field2 <> 2 AND
Field3 > 3 AND
Field4 >= 4 AND
Field5 < 5 AND
Field6 <= 6
```

## Inline Values

When one side of a comparison operator is criteria and the other side is an integer, string, date, Guid, etc. value, it is converted to a parameter criteria.
 
```cs
new Criteria("Field1") == 1 &
new Criteria("Field2") != "ABC" &
new Criteria("Field3") > DateTime.Now &
new Criteria("Field4") >= Guid.NewGuid() &
new Criteria("Field5") < 5L
```

```sql
Field1 == @p1 AND
Field2 <> @p2 AND
Field3 > @p3 AND
Field4 >= @p4 AND
Field5 < @p5
```

These parameters have corresponding values when a query containing the criteria is sent to SQL.

Automatic parameter numbering starts from 1 by default, but the last number is stored in the query the criteria is used with, so numbers might change.

Let's use the criteria in a query:

```cs
new SqlQuery()
    .From("MyTable")
    .Select("Field999")
    .Where(new Criteria("FirstOne") >= 999)
    .Where(new Criteria("SecondOne") >= 999)
    .Where(
        new Criteria("Field1") == 1 &
        new Criteria("Field2") != "ABC" &
        new Criteria("Field3") > DateTime.Now &
        new Criteria("Field4") >= Guid.NewGuid() &
        new Criteria("Field5") < 5L
    )
```

```sql
SELECT 
  Field999
FROM
  MyTable
WHERE
  FirstOne >= @p1 AND -- @p1 = 999
  SecondOne >= @p2 AND -- @p2 = 999
  Field1 == @p3 AND -- @p3 = 1
  Field2 <> @p4 AND -- @p4 = N'ABC'
  Field3 > @p5 AND -- @p5 = '2016-01-31T01:16:23'
  Field4 >= @p6 AND -- @p6 = '23123-DEFCD-....'
  Field5 < @p7 -- @p7 = 5
```

Here the same criteria that is listed before, used parameter numbers starting from 3, instead of 1. Because the prior 2 numbers were used for the other `WHERE` statements coming before it.

So parameter numbering uses the query as context. You shouldn't make assumptions about what the parameter name will be.

## ParamCriteria and Explicit Param Names

If you want to use some explicitly named parameter, you can make use of ParamCriteria:

```cs
new SqlQuery()
    .From("SomeTable")
    .Select("SomeField")
    .Where(new Criteria("SomeField") <= new ParamCriteria("@myparam"))
    .Where(new Criteria("SomeOtherField") == new ParamCriteria("@myparam"))
    .SetParam("@myparam", 5);
```

Here we set the param value using the `SetParam` extension of SqlQuery.

We could also declare this param beforehand and reuse it:

```cs
var myParam = new ParamCriteria("@myparam");

new SqlQuery()
    .From("SomeTable")
    .Select("SomeField")
    .Where(new Criteria("SomeField") <= myParam)
    .Where(new Criteria("SomeOtherField") == myParam)
    .SetParam(myParam.Name, 5);
```

## ConstantCriteria

If you don't want to use parameterized queries for some reason, you may put your values as ConstantCriteria objects. They will not be converted to auto parameters.

```cs
new SqlQuery()
    .From("MyTable")
    .Select("MyField")
    .Where(
        new Criteria("Field1") == new ConstantCriteria(1) &
        new Criteria("Field2") != new ConstantCriteria("ABC")
    )
```

```sql
SELECT 
  MyField
FROM
  MyTable
WHERE
  FirstOne >= 1
  SecondOne >= N'ABC'
```

## Null Comparison

In SQL, comparing against NULL values using operators like `==`, `!=` returns NULL. You should use IS NULL or IS NOT NULL for such comparisons.

Criteria objects don't overload comparisons against null (or object), so you may get errors if you try to write expressions like the below:

```cs
new Criteria("a") == null; // what is type of null?

int b? = null;
new Criteria("c") == b; // no overload for nullable types
```

These could be written using `IsNull` and the `Nullable Value` methods:

```cs
new Criteria("a").IsNull();
new Criteria("a").IsNotNull();
int? b = 5;
new Criteria("c") == b.Value;
```

If you are desperate to write Field = NULL, you could do this:

```cs
new Criteria("Field") == new Criteria("NULL")
```

## LIKE Operators

The `Criteria` object has methods `Like`, `NotLike`, `StartsWith`, `EndsWith`, `Contains`, and `NotContains` to help with `LIKE` operations.

`StartsWith`, `EndsWith`, `Contains`, and `NotContains` **escape their arguments by default** using `!` as the escape character, so wildcards in user input (`%`, `_`) don't change the meaning of the condition. `Like` / `NotLike` accept raw patterns instead:

```cs
new Criteria("a").Like("__C%") &         // raw pattern, used as is
new Criteria("b").NotLike("D%") &        // raw pattern, used as is
new Criteria("c").StartsWith("S") &      // "S" treated as literal text
new Criteria("d").EndsWith("X") &
new Criteria("e").Contains("This") &
new Criteria("f").NotContains("That")
```

```sql
a LIKE @p1 AND -- @p1 = N'__C%' (raw mask)
b NOT LIKE @p2 AND -- @p2 = N'D%' (raw mask)
c LIKE @p3 AND -- @p3 = N'S%'
d LIKE @p4 AND -- @p4 = N'%X'
e LIKE @p5 AND -- @p5 = N'%This%'
f NOT LIKE @p6 -- @p6 = N'%That%'
```

If the text contains LIKE specials, they are escaped with `!` and an `ESCAPE '!'` clause is appended (only when escaping was actually necessary, so ordinary criteria stay a simple `LIKE`). It is also appended when the text has a
backslash, which MySQL and PostgreSQL would take as an escape character without it:

```cs
new Criteria("Name").Contains("50%"); // "50%" does not match "500" anymore
new Criteria("Code").StartsWith("a_b");
```

```sql
Name LIKE @p1 ESCAPE '!' AND -- @p1 = N'%50!%%'
Code LIKE @p2 ESCAPE '!' -- @p2 = N'a!_b%'
```

Use [LikeEscaped](../../api/dotnet/Serenity.Net.Services/Serenity.Data/BaseCriteria/LikeEscaped.md) / [NotLikeEscaped](../../api/dotnet/Serenity.Net.Services/Serenity.Data/BaseCriteria/NotLikeEscaped.md) with a pre-escaped mask when you need an explicit escape character (defaults to `!`):

```cs
q.Where(fld.Name.LikeEscaped(pattern, escape: '\\'));
```

[Criteria.EscapeLikeWildcards](../../api/dotnet/Serenity.Net.Services/Serenity.Data/Criteria/EscapeLikeWildcards.md) escapes a literal value for a given escape character (escaping the escape character itself first, then `%`, `_` and `[`), returning the value unchanged when there is nothing to escape.

### UPPER() Function Criteria

For case-insensitive `LIKE` queries, all the `LIKE` methods accept an `upper` parameter that wraps both sides in an `UPPER(...)` function call — the resulting [FunctionCallCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/FunctionCallCriteria.md) / [UpperFunctionCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/UpperFunctionCriteria.md) is rendered by the server and can also be produced by the client's `Criteria` helpers:

```cs
q.Where(fld.Name.StartsWith("admin", upper: true));
// WHERE UPPER(T0.[Name]) LIKE UPPER(@p1)
```

Function arguments are validated and copied when the criteria is created, so they cannot be modified by the caller afterwards.

## IN and NOT IN Operators

Use an inline array to use IN or NOT IN:

```cs
new Criteria("A").In(1, 2, 3, 4, 5)
```

```sql
A IN (@p1, @p2, @p3, @p4, @p5) 
-- @p1 = 1, @p2 = 2, @p3 = 3, @p4 = 4, @p5 = 5
```

```cs
new Criteria("A").NotIn(1, 2, 3, 4, 5)
```

```sql
A NOT IN (@p1, @p2, @p3, @p4, @p5)
-- @p1 = 1, @p2 = 2, @p3 = 3, @p4 = 4, @p5 = 5
```

You may also pass any enumerable to IN method:

```cs
IEnumerable<int> x = new int[] { 1, 3, 5, 7, 9 };
new Criteria("A").In(x);
```

```sql
A IN (1, 3, 5, 7, 9)
-- @p1 = 1, @p2 = 3, @p3 = 5, @p4 = 7, @p5 = 9
```

It is also possible to use a subquery:

```cs
var query = new SqlQuery()
    .From("MyTable")
    .Select("MyField");
    
query.Where("SomeID").In(
    query.SubQuery()
        .From("SomeTable")
        .Select("SomeID")
        .Where(new Criteria("Balance") < 0));
```

```sql
SELECT 
  MyField
FROM
  MyTable
WHERE
  SomeID IN (
    SELECT 
        SomeID 
    FROM
        SomeTable
    WHERE
        Balance < @p1 -- @p1 = 0
  )
```

## NOT Operator

Use the `C#` `NOT` (`!`) operator to use NOT:

```cs
!(new Criteria("a") >= 5)
```

```sql
NOT (a >= @p1) -- @p1 = 5
```

## Usage with Field Objects

We have used the Criteria object constructor so far to build criteria. Field objects also have similar overloads, so they can be used in place of them and it is recommended.

For example, using Order, Detail, and Customer rows from the Northwind sample:

```cs
var o = OrderRow.Fields.As("o");
var od = OrderDetailRow.Fields.As("od");
var c = CustomerRow.Fields.As("c");
var query = new SqlQuery()
    .From(o)
    .Select(o.CustomerID);
    
query.Where(
    o.CustomerCountry == "France" &
    o.ShippingState == 1 &
    o.CustomerID.In(
        query.SubQuery()
            .From(c)
            .Select(c.CustomerID)
            .Where(c.Region == "North")) &
    new Criteria(
        query.SubQuery()
            .From(od)
            .Select(Sql.Sum(od.LineTotal.Expression))
            .Where(od.OrderID == o.OrderID)) >= 1000);
```

Its output would be:

```sql
SELECT 
    o.CustomerID AS [CustomerID] 
FROM 
    Orders o 
LEFT JOIN 
    Customers o_c ON (o_c.CustomerID = o.CustomerID) 
WHERE 
    o_c.[Country] = @p2
    AND (CASE WHEN 
        o.[ShippedDate] IS NULL THEN 0
     ELSE 1 
     END) = @p3 
    AND o.CustomerID IN (
        SELECT 
            c.CustomerID AS [CustomerID] 
        FROM 
            Customers c 
        WHERE 
            c.Region = @p1) 
    AND (SELECT 
        SUM((od.[UnitPrice] * od.[Quantity] - od.[Discount])) 
     FROM
        [Order Details] od 
     WHERE 
        od.OrderID = o.OrderID) >= @p4
```

## Criteria Object Types

The criteria system is built from a small set of classes that derive from `BaseCriteria`:

- [Criteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/Criteria.md) — a field name or SQL expression (the most common).
- [ValueCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/ValueCriteria.md) — wraps a value; used internally when you compare a field to an inline value (e.g. `field == 5`). It snapshots the passed values in its constructor, so a criteria can no longer be changed after creation.
- [ParamCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/ParamCriteria.md) — an explicitly named parameter (`@myparam`).
- [ConstantCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/ConstantCriteria.md) — a constant value that isn't parameterized.
- `BinaryCriteria` — combines two criteria with an operator (e.g. `a & b`).
- `UnaryCriteria` — applies a unary operator (e.g. `!a`, `a.IsNull()`).
- [FunctionCallCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/FunctionCallCriteria.md) — a function call (e.g. `UPPER(...)`).
- [UpperFunctionCriteria](../../api/dotnet/Serenity.Net.Services/Serenity.Data/UpperFunctionCriteria.md) — an `UPPER(...)` function call.

## CriteriaOperator

[CriteriaOperator](../../api/dotnet/Serenity.Net.Services/Serenity.Data/CriteriaOperator.md) is the enum of operators used by criteria: `Paren`, `Not`, `IsNull`, `IsNotNull`, `Exists`, `AND`, `OR`, `XOR`, `EQ`, `NE`, `GT`, `GE`, `LT`, `LE`, `In`, `NotIn`, `Like`, `NotLike`, and others. It's used internally by the criteria classes and by the JSON converter.

## JSON Serialization of Criteria

Criteria objects can be serialized to and from JSON. This is used when a client sends a criteria (e.g. a filter) to a service.

- [JsonCriteriaConverter](../../api/dotnet/Serenity.Net.Services/Serenity.Data/JsonCriteriaConverter.md) — serializes/deserializes a `BaseCriteria` to/from a JSON array structure (e.g. `["Field", ">", 5]`).
- [JsonSafeCriteriaConverter](../../api/dotnet/Serenity.Net.Services/Serenity.Data/JsonSafeCriteriaConverter.md) — like the above, but validates the criteria on deserialization for safety.

For `LIKE` criteria with an escape character, the serialized array contains a fourth member with the escape character (e.g. `["Name", "like", "%50!%%", "!"]`). Binary criteria without an escape character serialize as a three-element array. The client-side `Criteria.parse` supports the `ESCAPE` syntax as well — see [Criteria (Client-Side)](../ui/criteria.md).

## Validating User-Provided Criteria

When you accept a criteria from a client (e.g. a filter in a `ListRequest`), you should validate it to prevent SQL injection. [SafeCriteriaValidator](../../api/dotnet/Serenity.Net.Services/Serenity.Data/SafeCriteriaValidator.md) does this:

```cs
var validator = new SafeCriteriaValidator();
validator.Validate(criteria); // throws ValidationError if unsafe
```

It checks that:

- Every `Criteria` expression is a valid field name (via `SqlSyntax.IsValidIdentifier`).
- No `ParamCriteria` is used (parameter criteria are not supported in client-provided criteria).

The `JsonSafeCriteriaConverter` applies this validation automatically when deserializing criteria from JSON.

The converters above are for Newtonsoft.Json. The ones for System.Text.Json, which services use, are `CriteriaJsonConverter` and
`SafeCriteriaJsonConverter`, and the second one validates in the same way.

`ListRequest.Criteria` already has the safe converter. If a request class of your own has a `BaseCriteria` property, add the
converter to it. Without it, the property also takes SQL expressions from the client:

```cs
public class MyListRequest : ServiceRequest
{
    [JsonConverter(typeof(Serenity.JsonConverters.SafeCriteriaJsonConverter))]
    public BaseCriteria? Filter { get; set; }
}
```

The converter only checks that the names are valid, so also check
that the user can filter by them, or derive the request from `ListRequest` and use its `Criteria`, which the list handler checks
for you.

### Column Names That Are Not Identifiers

A safe validator accepts only bare identifiers as field names. If you let users filter the columns of any table or query, you can meet
names like `Unit Price`.

Use `ColumnCriteriaJsonConverter` for them, in the `[JsonConverter]` attribute of the property as above. It accepts any name that is not
empty, so use it only if your handler looks up each name in the columns it knows, and writes its own SQL for them.

You can also derive from `SafeCriteriaValidator`, and override `IsValidFieldName` to accept the names of your columns. Here too, write your
own SQL for these names, e.g. with the quoted name of the column, and never put a name from the request into the SQL as it is:

```cs
public class ColumnCriteriaValidator(ISet<string> columns) : SafeCriteriaValidator
{
    protected override bool IsValidFieldName(string name) => columns.Contains(name);
}
```

## BaseCriteriaVisitor

[BaseCriteriaVisitor](../../api/dotnet/Serenity.Net.Services/Serenity.Data/BaseCriteriaVisitor.md) is a visitor that walks a criteria tree. It's the base for `SafeCriteriaValidator` and can be used to inspect or transform criteria (e.g. to rewrite field references).