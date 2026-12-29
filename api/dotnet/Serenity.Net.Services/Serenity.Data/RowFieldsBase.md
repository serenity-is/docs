# RowFieldsBase class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Base class for row fields collection

```csharp
public class RowFieldsBase : Collection<Field>, IAlias, IHasDialect, IHaveJoins
```

## Public Members

| name | description |
| --- | --- |
| [AliasName](RowFieldsBase/AliasName.md) { get; } | Gets the name of the alias. |
| [ConnectionKey](RowFieldsBase/ConnectionKey.md) { get; } | Gets the connection key. |
| [Database](RowFieldsBase/Database.md) { get; } | Gets the database. |
| [Dialect](RowFieldsBase/Dialect.md) { get; } | Gets the dialect. |
| [FieldPrefix](RowFieldsBase/FieldPrefix.md) { get; set; } | Gets or sets the field prefix. |
| [GenerationKey](RowFieldsBase/GenerationKey.md) { get; set; } | Gets or sets the generation key. |
| [IdField](RowFieldsBase/IdField.md) { get; } | Gets the identifier field. |
| [Joins](RowFieldsBase/Joins.md) { get; } | List of all joins in entity |
| [LocalTextPrefix](RowFieldsBase/LocalTextPrefix.md) { get; set; } | Gets or sets the local text prefix. |
| [ModuleIdentifier](RowFieldsBase/ModuleIdentifier.md) { get; } | Gets the module identifier. |
| [NameField](RowFieldsBase/NameField.md) { get; } | Gets the name field. |
| [PrimaryKeys](RowFieldsBase/PrimaryKeys.md) { get; } | Gets the primary keys. |
| [RowIdentifier](RowFieldsBase/RowIdentifier.md) { get; } | Gets the row identifier. |
| [Schema](RowFieldsBase/Schema.md) { get; } | Gets the schema. |
| [SortOrders](RowFieldsBase/SortOrders.md) { get; } | Gets the sort orders. |
| [TableName](RowFieldsBase/TableName.md) { get; } | Gets the name of the table. |
| [TableOnly](RowFieldsBase/TableOnly.md) { get; } | Gets the table only. |
| [FindField](RowFieldsBase/FindField.md)(…) | Finds a field by its column or field name. |
| [FindFieldByPropertyName](RowFieldsBase/FindFieldByPropertyName.md)(…) | Finds a field by its C# property name. |
| [FindFieldByPropertyOrFieldName](RowFieldsBase/FindFieldByPropertyOrFieldName.md)(…) | Finds a field by its C# property name, falling back to its column or field name. |
| [FindFieldByPublicName](RowFieldsBase/FindFieldByPublicName.md)(…) | Finds a field by its public name: its C# property name, or its field name when it has no corresponding property. |
| [FindFieldByRequestName](RowFieldsBase/FindFieldByRequestName.md)(…) | Finds a field by a name that comes from a request. It is the same as [`FindFieldByPublicName`](./RowFieldsBase/FindFieldByPublicName.md), or as [`FindFieldByPropertyOrFieldName`](./RowFieldsBase/FindFieldByPropertyOrFieldName.md) if [`AllowFieldNamesInRequests`](./EntitySettings/AllowFieldNamesInRequests.md) is on. |
| [GetFieldsByAttribute](RowFieldsBase/GetFieldsByAttribute.md)(…) | Gets the fields that have an attribute of the specified type. |
| [GetFieldsByAttribute&lt;TAttr&gt;](RowFieldsBase/GetFieldsByAttribute.md)() | Gets the fields that have an attribute of the specified type. |
| [Initialize](RowFieldsBase/Initialize.md)(…) | Initializes the specified annotations. |
| [LockAlias](RowFieldsBase/LockAlias.md)() | Locks the alias. |
| [ReplaceAliasWith](RowFieldsBase/ReplaceAliasWith.md)(…) | Replaces the alias with. |
| static readonly [PotentiallySensitiveFieldNames](RowFieldsBase/PotentiallySensitiveFieldNames.md) | Field names that are potentially sensitive (e.g. password hash, secret, API key, 2FA data), and thus should not be selected, filtered, sorted, inserted or updated by default unless the developer explicitly allows it via the corresponding attributes. This is a name based heuristic: rows implementing interfaces like [`IPasswordRow`](./IPasswordRow.md) are additionally protected in request handlers, as their sensitive fields may have arbitrary names. |
| static [ParseDatabaseAndSchema](RowFieldsBase/ParseDatabaseAndSchema.md)(…) | Parses the database and schema. |

## Protected Members

| name | description |
| --- | --- |
| [RowFieldsBase](RowFieldsBase/RowFieldsBase.md)(…) | Initializes a new instance of the [`RowFieldsBase`](./RowFieldsBase.md) class. |
| virtual [AfterInitialize](RowFieldsBase/AfterInitialize.md)() | Afters the initialize. |
| virtual [CreateGeneratedFields](RowFieldsBase/CreateGeneratedFields.md)() | Should be only used by row source generator to create field objects it generated |
| virtual [GetFieldTypeToCreate](RowFieldsBase/GetFieldTypeToCreate.md)(…) | Gets the type of the field to create when a Field member is null. This can be overridden to provide custom field types for specific properties, especially when the field's type is Field, which is abstract and cannot be instantiated directly. By default, it returns the field's declared type. |
| override [InsertItem](RowFieldsBase/InsertItem.md)(…) | Inserts an element into the Collection at the specified index. |
| override [RemoveItem](RowFieldsBase/RemoveItem.md)(…) | Removes the element at the specified index of the Collection. |
| override [SetItem](RowFieldsBase/SetItem.md)(…) | Replaces the element at the specified index. |

## See Also

* interface [IAlias](./IAlias.md)
* interface [IHaveJoins](./IHaveJoins.md)
* class [Field](./Field.md)
* interface [IHasDialect](./IHasDialect.md)
* **Source:** *[RowFieldsBase.cs](https://github.com/serenity-is/Serenity/blob/65f98a384a482081d5ceb3c18fbda0bb830557ad/src/services/Entity/Row/RowFieldsBase.cs)*