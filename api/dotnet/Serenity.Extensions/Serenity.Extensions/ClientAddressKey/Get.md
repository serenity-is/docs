# ClientAddressKey.Get method

Gets the key of an address. An IPv6 client usually has a whole /64 network, so its addresses have the same key.

```csharp
public static string Get(IPAddress? address)
```

| parameter | description |
| --- | --- |
| address | The address, or null when it is not known, e.g. there is no request. |

## See Also

* class [ClientAddressKey](../ClientAddressKey.md)