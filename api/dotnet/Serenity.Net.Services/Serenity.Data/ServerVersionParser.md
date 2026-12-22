# ServerVersionParser class
**namespace:** *[Serenity.Data](../README.md#serenity.data-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

Reads the version of a database server from a text, e.g. the ServerVersion of a connection or a connection setting, see [`ServerVersion`](./ISqlDialect/ServerVersion.md).

```csharp
public static class ServerVersionParser
```

## Public Members

| name | description |
| --- | --- |
| const [Auto](ServerVersionParser/Auto.md) | The value of the ServerVersion connection setting that reads the version from the server, when a connection is opened for the first time. |
| static [IsAuto](ServerVersionParser/IsAuto.md)(…) | Gets a value indicating whether a ServerVersion setting is [`Auto`](./ServerVersionParser/Auto.md). |
| static [Parse](ServerVersionParser/Parse.md)(…) | Reads the first version in a text, e.g. 8.0.36 of "8.0.36", 3.0.10.33601 of "WI-V3.0.10.33601 Firebird 3.0", or 10.6.12 of "5.5.5-10.6.12-MariaDB", which MariaDB gives through the protocol of MySQL. A single number, e.g. "8", is 8.0. |

## See Also

* **Source:** *[ServerVersionParser.cs](https://github.com/serenity-is/Serenity/blob/f4a2bc8c20b99136910777758c3b2363d6484f08/src/services/Data/Dialects/ServerVersionParser.cs)*