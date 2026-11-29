# EmailAssociation constructor

A record a message is about, e.g. the order of an invoice email, which the email queue keeps so that the emails of the record can be listed, e.g. on a tab of its dialog.

```csharp
public EmailAssociation(string EntityType, string EntityId)
```

| parameter | description |
| --- | --- |
| EntityType | The type of the record, for a row its RowIdentifier, e.g. "Northwind.Order". |
| EntityId | The ID of the record, as text. |

## See Also

* record [EmailAssociation](../EmailAssociation.md)