# EntityNotesAttribute class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Indicates whether the records of the entity have notes, a conversation of the users about a record, e.g. in the Notes tab of its dialog: with no argument or true, they have, and with false, they have not. The configuration of the notes can still include or exclude an entity whatever its attribute says. This feature is only available in premium app.

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class EntityNotesAttribute : Attribute
```

| parameter | description |
| --- | --- |
| value | Whether the records of the entity have notes, true by default. |

## Public Members

| name | description |
| --- | --- |
| [EntityNotesAttribute](EntityNotesAttribute/EntityNotesAttribute.md)(…) | Indicates whether the records of the entity have notes, a conversation of the users about a record, e.g. in the Notes tab of its dialog: with no argument or true, they have, and with false, they have not. The configuration of the notes can still include or exclude an entity whatever its attribute says. This feature is only available in premium app. |
| [Value](EntityNotesAttribute/Value.md) { get; } | Gets whether the records of the entity have notes. |

## See Also

* **Source:** *[EntityNotesAttribute.cs](https://github.com/serenity-is/Serenity/blob/fef9f29d2b3f31120660d32672b09fc1e4c81f9e/src/services/Data/Mapping/EntityNotesAttribute.cs)*