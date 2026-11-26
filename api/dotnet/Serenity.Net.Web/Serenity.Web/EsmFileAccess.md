# EsmFileAccess class
**namespace:** *[Serenity.Web](../README.md#serenity.web-namespace)*   **assembly**: *[Serenity.Net.Web](../README.md)*

The access to a file that [`EsmAccessPolicy`](./EsmAccessPolicy.md) determines.

```csharp
public class EsmFileAccess
```

## Public Members

| name | description |
| --- | --- |
| static readonly [Hidden](EsmFileAccess/Hidden.md) | A file that is never served. |
| static readonly [NotHandled](EsmFileAccess/NotHandled.md) | Not a file the policy handles. |
| static readonly [Public](EsmFileAccess/Public.md) | A file that is served to everyone. |
| static [Restricted](EsmFileAccess/Restricted.md)(…) | A file that is served only to users with one of the permissions. |
| [Kind](EsmFileAccess/Kind.md) { get; } | The kind of access. |
| [Permissions](EsmFileAccess/Permissions.md) { get; } | For Restricted, the permissions of the entry points that reach the file. The file is served to users with any of them. |

## See Also

* **Source:** *[EsmFileAccess.cs](https://github.com/serenity-is/Serenity/blob/58a4ac92bb07648887fd898e518e8e0e5c846ac3/src/web/Mvc/EsmAccess/EsmFileAccess.cs)*