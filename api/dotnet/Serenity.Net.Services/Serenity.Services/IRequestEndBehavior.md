# IRequestEndBehavior interface
**namespace:** *[Serenity.Services](../README.md#serenity.services-namespace)*   **assembly**: *[Serenity.Net.Services](../README.md)*

This is an extension for save, delete and undelete behaviors that should be called when the handler ends, whatever the reason. It is useful for behaviors that keep something about a handler while it runs, e.g. in the unit of work.

```csharp
public interface IRequestEndBehavior
```

## Members

| name | description |
| --- | --- |
| [OnRequestEnd](IRequestEndBehavior/OnRequestEnd.md)(…) | Called when a handler ends |

## Remarks

It is called once for a request, after all other methods of the behaviors, also if there is nothing to do, e.g. as the record was already deleted. Unlike [`ISaveExceptionBehavior`](./ISaveExceptionBehavior.md) and the similar ones, which are only called for an error of the SQL command, it is called for errors of any step, e.g. of a validation or of another behavior. It should not throw, as that hides the original exception.

## See Also

* **Source:** *[IRequestEndBehavior.cs](https://github.com/serenity-is/Serenity/blob/98862443b15dacfb48f23e7b2ed95b2e0ab404a3/src/services/RequestHandlers/Behavior/IRequestEndBehavior.cs)*