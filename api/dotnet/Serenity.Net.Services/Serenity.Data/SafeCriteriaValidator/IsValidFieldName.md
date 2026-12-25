# SafeCriteriaValidator.IsValidFieldName method

Returns whether a name can be the one of a field, which is a bare identifier by default.

```csharp
protected virtual bool IsValidFieldName(string name)
```

| parameter | description |
| --- | --- |
| name | The name, which is not empty. |

## Remarks

Client criteria is limited to bare field names. Do not broaden this to aliases, quoted identifiers, or SQL expressions, as the visitor can't distinguish a trusted framework-created criteria from client input. A validator that knows the columns can accept their names with other characters, e.g. a space, when only its own SQL for them is written.

## See Also

* class [SafeCriteriaValidator](../SafeCriteriaValidator.md)