# Entities (Row)

Serenity entity system is a Micro-ORM that is in love with SQL just like Dapper. 

Unlike full-blown ORMs like NHibernate / Entity Framework, Serenity provides the minimum features required to map and query databases with intelli-sense, compile-time checking, and easy refactoring.

Serenity entities are usually named like *XYZRow*. They are subclasses of *Serenity.Data.Row*.

Let's define a simple row class:


```cs
using Serenity.Data;

public class SimpleRow : Row<SimpleRow.RowFields>
{
    public string? Name
    {
        get => fields.Name[this];
        set => fields.Name[this] = value;
    }
    
    public int? Age
    {
        get => fields.Age[this];
        set => fields.Age[this] = value;
    }
    
    public class RowFields : RowFieldsBase
    {
        public StringField Name = null!;
        public Int32Field Age = null!;
    }
}
```

Yes, it looks a bit more complicated than a simple POCO class. This is required to make some features work without using proxy classes like some ORMs use.

This structure allows us to build queries with zero reflection, do assignment tracking, and enable INotifyPropertyChanged when required. It makes it also possible to work with custom, user-defined fields.

Rows are JSON serializable, so they can be returned from services without any problems. You don't need extra POCO/DTO classes unless you have a good reason to use them.

Let's study parts of a row declaration.

```cs
public class SimpleRow : Row<SimpleRow.RowFields>
```

Here we define an entity named SimpleRow, which should map to a table named `Simple` in the database.

*Row* suffix here is not required but is common practice, and it prevents clashes with other class names.

All entity classes should derive from `Serenity.Data.Row<TFields>` generic base class which accepts the type of `RowFields` class for the row with the field definitions.

```cs
public string? Name
{
    get => fields.Name[this];
    set => fields.Name[this] = value;
}
```

Now we declare our first property. This property maps to a database column named `Name` in the `Simple` table.

It is not possible to use an auto property here (like `get; set;`). Field values must be read and set through a special object called *Field*.

Field objects are very similar to WPF dependency properties. Here is a dependency property declaration sample:

```cs
public static readonly DependencyProperty MyCustomProperty = 
    DependencyProperty.Register("MyCustom", typeof(string), typeof(Window1));

public string MyCustom
{
    get { return this.GetValue(MyCustomProperty) as string; }
    set { this.SetValue(MyCustomProperty, value); }
}
```

Here we define a static dependency property object (MyCustomProperty), that contains property metadata and allows us to set and get property value through its *GetValue* and *SetValue* methods. Dependency properties allow WPF to offer features like validation, data binding, animation, and more.

Similar to dependency properties, `Field` objects contain column metadata and clear the way for some features like assignment tracking, building queries without expression trees, change notifications, etc.

While dependency properties are declared as static members in the class they are used, Field objects are declared in a nested class named RowFields. This allows grouping and referencing them easier, without having to add *Field* or *Property* suffix, and keeps our entity clear from field declarations.

One instance of the RowFields class is shared between all the row instances of a particular type, so it is also similar to a static object.

```cs
public Int32? Age
{
    get => Fields.Age[this];
    set => Fields.Age[this] = value;
}
```

Here is our second property, named `Age`, with type `int?`.

Serenity entity properties are always nullable, even if the database column is not nullable. We never use zero in place of null. 

This might seem unlogical if you have a background in other ORMs, but consider that it is possible for a not-null field to have a null value, if you query it through a left/right join. How can you say, if its retrieved value is null or zero in that case?

Value types are declared with `?` (e.g. `int?`), and reference types are also declared nullable (`string?`, `List<T>?`) because a row property can be null even when the column is not. When `<Nullable>` is `enable` or `annotations` in your project, the generated rows follow this convention.

```cs
public SimpleRow()
{
}
```

Now we define SimpleRow's parameterless constructor. This is optional unless you need to write some statements inside the constructor.

```cs
public class RowFields : RowFieldsBase
{
    public StringField Name = null!;
    public Int32Field Age = null!;
}
```

Here we define our nested class that contains the field objects. It should be derived from `Serenity.Data.RowFieldsBase`. *RowFieldsBase* is a special class closely related to *Row* that contains table and field metadata.

We declared a `StringField` and an `Int32Field`. Their type is based on their property types, and they must match exactly.

Their names should also match the property names, or you'll get an initialization error.

When `<Nullable>` is `enable` or `annotations`, the generated fields get the null-forgiving `= null!` initializer to suppress nullable warnings until the framework initializes them. With nullable disabled, they are emitted as `= null` (or without an initializer) instead.

Serenity automatically creates these field objects based on the corresponding property declaration, matching them by the property name.

It's also possible to initialize them in the RowFields constructor manually, but not recommended, except for special customizations.

## StartSharp and Row Fields Source Generator

If you are using `StartSharp` and have a reference to the `Serenity.Pro.Coder` package, it is possible to simplify the above row declaration by using a `[GenerateFields]` attribute. Since C# 13 supports partial properties, you declare the properties without getter/setter bodies:

```cs
[GenerateFields]
public partial class SimpleRow
{
    public partial string? Name { get; set; }
    public partial int? Age { get; set; }
}
```

This looks simpler than the original row definition but they are functionally equal.

The source generator in `Serenity.Pro.Coder` generates the following partial class for you:

```cs
using Serenity.Data;

partial class SimpleRow : Row<SimpleRow.RowFields>
{
    private string? name;
    private int? age;

    public partial string? Name
    {
        get { if (name is null && ((IRow)this).TrackWithChecks) OnFieldGet(fields.Name); return name; }
        set { name = value; if (((IRow)this).TrackAssignments) OnFieldSet(fields.Name); }
    }

    public partial int? Age
    {
        get { if (age is null && ((IRow)this).TrackWithChecks) OnFieldGet(fields.Age); return age; }
        set { age = value; if (((IRow)this).TrackAssignments) OnFieldSet(fields.Age); }
    }

    public partial class RowFields : RowFieldsBase
    {
        public StringField Name = null!;
        public Int32Field Age = null!;

        protected override void CreateGeneratedFields()
        {
            Name = new StringField(this, "Name", null, 0, FieldFlags.Default,
                getValue: row => ((SimpleRow)row).name,
                setValue: (row, value) => ((SimpleRow)row).name = value);

            Age = new Int32Field(this, "Age", null, 0, FieldFlags.Default,
                getValue: row => ((SimpleRow)row).age,
                setValue: (row, value) => ((SimpleRow)row).age = value);
        }
    }
}
```

This is also more performant, as private fields are used to store field values instead of an internal dictionary.

> The generator fills in the getter/setter bodies (with assignment tracking and `TrackWithChecks` support), so you only write the partial property declaration. C# 13+ is required for this.

The generated properties have the same modifiers and accessors as yours, e.g. `virtual`, `required` or `private set`. Some rules:

- Value types must be nullable, e.g. `int?` and not `int`, as a value may not be loaded. The build shows an error otherwise.
- A property that is not partial is only a field of the row if it uses one, e.g. `get => fields.Name[this]`, or if it has a public setter.
  So you can add calculated properties like `public string Label => $"{Name} ({Age})";`, and static or private ones.
- A row can also be declared in another class. That class must be `partial` too.

It is also possible to use a nested `RowTemplate` class. Please note that defining a RowTemplate is not recommended since 6.8.1, as it might sometimes cause unexpected issues related to attributes and their parameters, as the source generator has to copy them from the template to the row class, and some of those attributes might be generated by another source generator like `ClientTypesSourceGenerator` on the fly.

```cs
public partial class SimpleRow
{
    private class RowTemplate
    {
        public string? Name { get; set; }
        public int? Age { get; set; }
    }
}
```

The source generator in `Serenity.Pro.Coder` generates the following partial class for you:

```cs
using Serenity.Data;

partial class SimpleRow : Row<SimpleRow.RowFields>
{
    private string? name;
    private int? age;

    public string? Name
    {
        get => fields.Name[this];
        set => fields.Name[this] = value;
    }

    public int? Age
    {
        get => fields.Age[this];
        set => fields.Age[this] = value;
    }

    public partial class RowFields : RowFieldsBase
    {
        public StringField Name = null!;
        public Int32Field Age = null!;

        protected override void CreateGeneratedFields()
        {
            Name = new StringField(this, "Name", null, 0, FieldFlags.Default,
                getValue: row => ((SimpleRow)row).name,
                setValue: (row, value) => ((SimpleRow)row).name = value);

            Age = new Int32Field(this, "Age", null, 0, FieldFlags.Default,
                getValue: row => ((SimpleRow)row).age,
                setValue: (row, value) => ((SimpleRow)row).age = value);
        }
    }
}
```

## Entity Contracts

Rows implement a set of interfaces that the services and UI use to work with entities generically. The most important ones:

- [IEntity](../../api/dotnet/Serenity.Net.Services/Serenity.Data/IEntity.md) — the base contract; exposes the `Table` name.
- [IEntityWithJoins](../../api/dotnet/Serenity.Net.Services/Serenity.Data/IEntityWithJoins.md) — an entity that also exposes its joins (`IEntity` + `IHaveJoins`).
- [IRow](../../api/dotnet/Serenity.Net.Services/Serenity.Data/IRow.md) — the row contract (`IEntityWithJoins` + field access, cloning, assignment tracking, dictionary data). Every row implements this.
- [IEditableRow](../../api/dotnet/Serenity.Net.Services/Serenity.Data/IEditableRow.md) — adds editing support (`IEditableObject`, `INotifyPropertyChanged`, validation errors, change tracking) for desktop apps, grids, and similar scenarios.

```cs
public interface IEntity
{
    string Table { get; }
}

public interface IRow : IEntityWithJoins
{
    IRow CreateNew();
    IRow CloneRow();
    RowFieldsBase Fields { get; }
    void OnFieldSet(Field field);
    void OnFieldGet(Field field);
    // ...
}
```

These contracts are what allow request handlers, behaviors, and the UI to operate on any row type without knowing its concrete type.

## Notes and Audit Labels (StartSharp)

`[EntityNotes]` on a row opts its records into the StartSharp Notes tab; `[EntityNotes(false)]` opts them out.
The feature's Include and Exclude settings can also select rows, and its services, endpoint and client registration
must be configured. See [Notes on Records](../../startsharp/features/entity-notes.md) for setup and authorization.

`[AuditLabel(nameof(ProductID))]` on a row identifies records in the StartSharp audit log by the named fields, for
example an order line by its product. Multiple values are joined in order; a foreign key resolves to the related
record's name after the save commits. Prefer table fields, which are available for updates and deletes; other fields
are used only if their values are present. `IAuditLog.UpdateLabels` is the post-commit hook for an audit store to
update event and detail labels; its default implementation does nothing. See [Audit Log](../../startsharp/features/data-audit-log.md).

To write a custom audit event only when a change commits, pass its unit of work and row type:

```cs
auditLog.Write(auditEvent, unitOfWork, typeof(OrderRow));
```

The default `IAuditLog` implementation writes after commit and traces errors without failing the committed change. The
StartSharp audit store writes in the transaction when the log shares the record's database, or after commit otherwise.

## JSON Serialization of Rows

Rows are JSON serializable, so they can be returned from services directly. Serenity provides a custom JSON converter, [RowJsonConverter](../../api/dotnet/Serenity.Net.Services/Serenity.JsonConverters/RowJsonConverter.md), that knows how to serialize and deserialize rows — including only the assigned fields, handling field names, and working with the row's field metadata.

The converter is registered automatically in the `JSON.Defaults` options (see [JSON Serialization](../json.md)), so rows serialize correctly through MVC and the `JSON` helper without extra configuration.

There's also a Newtonsoft.Json version, `Newtonsoft.JsonRowConverter`, used by the legacy `JsonSettings` (compat only).

## See Also

- [Row Fields](row-fields.md)
- [Mapping](mapping.md)
- [Field Flags](field-flags.md)
- [JSON Serialization](../json.md)