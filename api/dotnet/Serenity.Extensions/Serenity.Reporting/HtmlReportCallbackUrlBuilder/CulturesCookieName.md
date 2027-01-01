# HtmlReportCallbackUrlBuilder.CulturesCookieName field

The cookie with the cultures that the report must have, which are the ones of the current request or job, e.g. "en-GB.en" for the formats and the texts. The language and format cookies are not enough for it, as they come after the choices of the user. It has no effect in an application that doesn't use the languages of the site.

```csharp
public const string CulturesCookieName;
```

## See Also

* class [HtmlReportCallbackUrlBuilder](../HtmlReportCallbackUrlBuilder.md)