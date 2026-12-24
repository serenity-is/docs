# CssBundlingOptions.ProcessImports property

Gets or sets whether CSS `@import` statements in bundle source files should be processed and their contents embedded into the bundle. Relative imports at the start of a file are embedded, and put in a block with the same condition if they have a media query, `layer` or `supports`. External and absolute imports, and the ones that can't be embedded are moved to the top of the bundle, as browsers ignore them after the first rule. Defaults to `true`. Set to `false` to disable import processing entirely.

```csharp
public bool? ProcessImports { get; set; }
```

## See Also

* class [CssBundlingOptions](../CssBundlingOptions.md)