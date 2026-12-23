# ClientAddressKey class
**namespace:** *[Serenity.Extensions](../README.md#serenity.extensions-namespace)*   **assembly**: *[Serenity.Extensions](../README.md)*

Gets the key that the attempts of a client are counted under, from its address.

```csharp
public static class ClientAddressKey
```

## Public Members

| name | description |
| --- | --- |
| static [Get](ClientAddressKey/Get.md)(…) | Gets the key of an address. An IPv6 client usually has a whole /64 network, so its addresses have the same key. |

## See Also

* **Source:** *[ClientAddressKey.cs](https://github.com/serenity-is/Serenity/blob/3987f0dc838122f776da5102c3da363f79935802/common-features/src/extensions/Modules/RateLimiting/ClientAddressKey.cs)*