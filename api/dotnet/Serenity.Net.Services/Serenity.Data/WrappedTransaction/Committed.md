# WrappedTransaction.Committed event

Occurs once after the transaction is committed, and is detached from its connection, e.g. to do something in another database only when this one is saved. It doesn't occur when the transaction is rolled back, or disposed without a commit. The handlers should not throw, as what they follow is already saved.

```csharp
public event Action? Committed;
```

## See Also

* class [WrappedTransaction](../WrappedTransaction.md)