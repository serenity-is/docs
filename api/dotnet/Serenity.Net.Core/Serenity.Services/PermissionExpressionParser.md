# PermissionExpressionParser class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Parses and evaluates logical permission expressions containing `!`, `&`, `|`, and parentheses.

```csharp
public static class PermissionExpressionParser
```

## Public Members

| name | description |
| --- | --- |
| static [Evaluate](PermissionExpressionParser/Evaluate.md)(…) | Evaluates tokens in Reverse Polish Notation produced by [`ShuntingYard`](./PermissionExpressionParser/ShuntingYard.md). |
| static [HasPermission](PermissionExpressionParser/HasPermission.md)(…) | Checks a permission that may be a logical expression. A single permission key is passed to *hasPermissionKey* as is, while for an expression, each permission key in it is passed separately and the results are combined with the operators. |
| static [IsExpression](PermissionExpressionParser/IsExpression.md)(…) | Returns true if the permission is a logical expression, e.g. contains `!`, `&`, `|` or parentheses, rather than a single permission key. |
| static [ShuntingYard](PermissionExpressionParser/ShuntingYard.md)(…) | Converts tokens to Reverse Polish Notation using the shunting-yard algorithm. |
| static [Tokenize](PermissionExpressionParser/Tokenize.md)(…) | Tokenizes a permission expression into individual operators, parentheses, and permission keys. |

## See Also

* **Source:** *[PermissionExpressionParser.cs](https://github.com/serenity-is/Serenity/blob/9cc251ffac6efcdd52562f63af91fb0f9fa79f43/src/core/Authorization/PermissionExpressionParser.cs)*