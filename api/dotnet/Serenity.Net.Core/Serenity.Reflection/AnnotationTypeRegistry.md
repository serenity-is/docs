# AnnotationTypeRegistry class
**namespace:** *[Serenity.Reflection](../README.md#serenity.reflection-namespace)*   **assembly**: *[Serenity.Net.Core](../README.md)*

The default annotation type registry.

```csharp
public class AnnotationTypeRegistry : IAnnotationTypeRegistry, IDisposable
```

## Public Members

| name | description |
| --- | --- |
| [AnnotationTypeRegistry](AnnotationTypeRegistry/AnnotationTypeRegistry.md)(…) | Creates a new instance. |
| [Dispose](AnnotationTypeRegistry/Dispose.md)() |  |
| [GetAnnotationTypesFor](AnnotationTypeRegistry/GetAnnotationTypesFor.md)(…) | Gets the annotation types for the given type. |

## Remarks

Scans the [`ITypeSource`](../Serenity.Abstractions/ITypeSource.md) on first use and keeps the annotation types, as scanning all types again for each row type takes a noticeable part of the application start. When the type source also implements [`IChangeTokenProvider`](../Serenity.Abstractions/IChangeTokenProvider.md), they are scanned again after its change token fires.

## See Also

* interface [IAnnotationTypeRegistry](./IAnnotationTypeRegistry.md)
* **Source:** *[AnnotationTypeRegistry.cs](https://github.com/serenity-is/Serenity/blob/3a648dbc4563c28fe7955824687f80567aed9dd1/src/core/Reflection/AnnotationTypeRegistry.cs)*