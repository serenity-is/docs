# PermissionExpressionParser class
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

Parses and evaluates logical permission expressions containing `!`, `&`, `|`, and parentheses. A permission key that contains spaces, or one of these characters, has to be in double quotes in an expression, e.g. `"Sales Reports"|Sales:View`.

```csharp
public static class PermissionExpressionParser
```

## Public Members

| name | description |
| --- | --- |
| static [Evaluate](PermissionExpressionParser/Evaluate.md)(…) | Evaluates tokens in Reverse Polish Notation produced by [`ShuntingYard`](./PermissionExpressionParser/ShuntingYard.md). |
| static [HasPermission](PermissionExpressionParser/HasPermission.md)(…) | Checks a permission that may be a logical expression. A single permission key is passed to *hasPermissionKey* as is, while for an expression, each permission key in it is passed separately and the results are combined with the operators. |
| static [IsExpression](PermissionExpressionParser/IsExpression.md)(…) | Returns true if the permission is a logical expression, e.g. contains `!`, `&`, `|` or parentheses, rather than a single permission key. |
| static [IsValid](PermissionExpressionParser/IsValid.md)(…) | Returns true if a permission can be checked by [`HasPermission`](./PermissionExpressionParser/HasPermission.md), i.e. it is a single permission key, or a logical expression that is written correctly. An empty one is valid, as being required is another concern. |
| static [ShuntingYard](PermissionExpressionParser/ShuntingYard.md)(…) | Converts tokens to Reverse Polish Notation using the shunting-yard algorithm. |
| static [Tokenize](PermissionExpressionParser/Tokenize.md)(…) | Tokenizes a permission expression into individual operators, parentheses, and permission keys. |
| static [ToOperand](PermissionExpressionParser/ToOperand.md)(…) | Gets a permission in the form that it can be used in as a part of an expression: another expression is put in parentheses, and a permission key that contains spaces in double quotes. |

## See Also

* **Source:** *[PermissionExpressionParser.cs](https://github.com/serenity-is/Serenity/blob/d60f0f08addb4bd7854c0058677cacc25089a560/src/core/Authorization/PermissionExpressionParser.cs)*