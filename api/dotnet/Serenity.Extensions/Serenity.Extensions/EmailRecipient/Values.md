# EmailRecipient.Values property

Other values for the placeholders of a personalized message, e.g. "Branch". The properties of the recipient (`Address`, `DisplayName`, `Username`, `UserId`) win over a value of the same name.

```csharp
public IDictionary<string, object?>? Values { get; set; }
```

## See Also

* record [EmailRecipient](../EmailRecipient.md)