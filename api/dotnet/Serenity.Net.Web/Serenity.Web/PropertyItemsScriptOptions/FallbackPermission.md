# PropertyItemsScriptOptions.FallbackPermission property

Permission used for form and columns scripts without a BasedOnRow attribute, when [`PublicByDefault`](./PublicByDefault.md) is false. Defaults to Deny. It does not apply to scripts based on a row without a ReadPermission, which are always denied.

```csharp
public string? FallbackPermission { get; set; }
```

## See Also

* class [PropertyItemsScriptOptions](../PropertyItemsScriptOptions.md)