# FileReadAccessAttribute.AllowOwnUser property

Gets or sets a value indicating whether the users can read the file of their own user record, e.g. their picture, even if they can't open the user records. It only has an effect in the user row of the application. Default is false, as such a row may also have files that are only for the ones who manage the users.

```csharp
public bool AllowOwnUser { get; set; }
```

## See Also

* class [FileReadAccessAttribute](../FileReadAccessAttribute.md)