# FilePageBase.Read method

Serves an uploaded file.

```csharp
public virtual IActionResult Read(string pathInfo, IUploadFileResponder responder)
```

| parameter | description |
| --- | --- |
| pathInfo | The path of the file |
| responder | The responder, which checks who can read it |

## See Also

* interface [IUploadFileResponder](../../../Serenity.Net.Web/Serenity.Web/IUploadFileResponder.md)
* class [FilePageBase](../FilePageBase.md)