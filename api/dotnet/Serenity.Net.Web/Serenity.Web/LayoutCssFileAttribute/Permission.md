# LayoutCssFileAttribute.Permission property

Permission (or permission expression) required to include the file. Default is "*", e.g. everyone including anonymous users, as layout styles are usually needed on pages like the login page too. The file is left out of the layout for users without it, and a bundle with such a file requires the permission too.

```csharp
public string Permission { get; set; }
```

## See Also

* class [LayoutCssFileAttribute](../LayoutCssFileAttribute.md)