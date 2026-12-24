# ServiceAuthorizeAttribute.Override property

Gets or sets whether this attribute should override the controller level attribute if any. The default is `true`. Attributes of the same level, e.g. the one of an action and an inherited one of another type, never override each other, so the user needs the permissions of both.

```csharp
public bool Override { get; set; }
```

## See Also

* class [ServiceAuthorizeAttribute](../ServiceAuthorizeAttribute.md)