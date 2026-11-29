# EmailAssociation record
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

A record a message is about, e.g. the order of an invoice email, which the email queue keeps so that the emails of the record can be listed, e.g. on a tab of its dialog.

```csharp
public record EmailAssociation
```

## Public Members

| name | description |
| --- | --- |
| [EmailAssociation](EmailAssociation/EmailAssociation.md)(…) | A record a message is about, e.g. the order of an invoice email, which the email queue keeps so that the emails of the record can be listed, e.g. on a tab of its dialog. |
| static [For&lt;TRow&gt;](EmailAssociation/For.md)(…) | An association with the record of a row type with the ID. |
| [EntityId](EmailAssociation/EntityId.md) { get; set; } | The ID of the record, as text. |
| [EntityType](EmailAssociation/EntityType.md) { get; set; } | The type of the record, for a row its RowIdentifier, e.g. "Northwind.Order". |

## See Also

* **Source:** *[EmailAssociation.cs](https://github.com/serenity-is/Serenity/blob/fa9bd80925bdce1a68ed9dbfef8f7c1b538f1d2c/common-features/src/extensions/Modules/EmailSender/EmailAssociation.cs)*