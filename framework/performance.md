# Performance

This page collects performance guidance for Serenity client-side code: debouncing, lazy loading, lookup caching, and large-grid considerations.

## Debouncing

`debounce(func, wait, immediate?)` delays invoking a function until after `wait` ms have elapsed since the last call. This is useful for expensive operations triggered by frequent events (typing, resizing, scrolling):

```ts
import { debounce } from "@serenity-is/corelib";

const onResize = debounce(() => layout(), 150);
window.addEventListener("resize", onResize);
```

The debounced function exposes helpers:

- `clear()` — cancels a pending invocation.
- `flush()` — runs a pending invocation immediately.

```ts
const save = debounce(() => api.save(data), 500);
save();
save();
save.flush(); // runs now instead of waiting
```

With `immediate: true`, the function runs on the leading edge and subsequent calls within `wait` ms are ignored:

```ts
const track = debounce(() => analytics.send(), 200, true);
```

Nothing is pending then, so `flush()` only lets the next call run at once.

## Lazy Loading

`LazyLoadHelper` executes callbacks when an element becomes visible:

```ts
import { LazyLoadHelper } from "@serenity-is/corelib";

// Run once when the element becomes visible
LazyLoadHelper.executeOnceWhenShown(element, () => {
    // load expensive content
});

// Run every time the element becomes visible
LazyLoadHelper.executeEverytimeWhenShown(element, () => {
    // refresh content
});
```

This is useful for deferring expensive initialization until the user actually sees the content.

## Lookup Caching

Lookups are cached client-side. Use the async lookup helpers to avoid blocking the UI thread:

```ts
import { getLookupAsync } from "@serenity-is/corelib";

const lookup = await getLookupAsync("MyModule.MyLookup");
```

Lookups reload automatically when the server-side lookup script changes (via `reloadLookup`).

## Large Grids

SleekGrid renders only visible rows (virtual scrolling), so it handles large datasets efficiently. To keep grids fast:

- **Use server-side paging** — the `RemoteView` sends `Skip`/`Take` so only the current page is loaded.
- **Use quick filters and advanced filters** — they push filtering to the server.
- **Avoid expensive formatters** — keep cell formatters cheap; use `asyncPostRender` for expensive cell content.
- **Use `beginUpdate()`/`endUpdate()`** — batch multiple view changes into one refresh:

```ts
this.view.beginUpdate();
// make multiple changes
this.view.endUpdate(); // refreshes once
```

## Async Data Loading

Prefer the async variants of data-loading helpers to avoid blocking the UI thread:

- `getLookupAsync` instead of `getLookup`.
- `getColumnsDataAsync` instead of `getColumnsData`.
- `getFormDataAsync` instead of `getFormData`.
- `getRemoteDataAsync` instead of `getRemoteData`.

## Compression

Scripts and CSS files are already compressed. Pages and the answers of services are not, unless you turn it on in your web server. It is worth it:
a page of 59 KB, half of which is the menu, gets 8 KB, and a list of 100 records 2 KB instead of 27.

In **nginx**, add this to the `http` or `server` block. Pages (`text/html`) are always included:

```nginx
gzip on;
gzip_proxied any;
gzip_vary on;
gzip_min_length 1024;
gzip_types application/json text/plain;
```

In **IIS**, install *Dynamic Content Compression* (Windows Features, or *Performance* in the roles of Windows Server), and turn it on in the
*Compression* page of the site. For JSON, add its type to the `applicationHost.config`:

```powershell
& "$env:windir\System32\inetsrv\appcmd.exe" set config -section:system.webServer/httpCompression /+"dynamicTypes.[mimeType='application/json; charset=utf-8',enabled='True']" /commit:apphost
```

Then open the developer tools of your browser, and check that the page and a `List` request have a `Content-Encoding` header.

> We don't turn it on in the application, as compressing over HTTPS has a known weakness: if a page shows a secret together with a text that comes from
> the address, somebody who can watch the traffic of a user may guess the secret. If you have such pages, turn compression off for them.

## Database

- Add indexes for the columns that lists filter and join by. Many databases, e.g. SQL Server, PostgreSQL and Oracle, don't create one for a foreign
  key. Without an index on `OrderDetails.OrderID`, opening an order reads the lines of all orders.
- Far pages and sorts of large tables are fast by default, see
  [Far Pages of Large Tables](../services/list_request_handler.md#far-pages-of-large-tables).

## See Also

- [debounce (API reference)](../api/js/corelib/functions/debounce.md) — the debounce helper.
- [LazyLoadHelper (API reference)](../api/js/corelib/@serenity-is/namespaces/LazyLoadHelper/README.md) — lazy loading helpers.
- [executeOnceWhenVisible (API reference)](../api/js/corelib/functions/executeOnceWhenVisible.md), [executeEverytimeWhenVisible (API reference)](../api/js/corelib/functions/executeEverytimeWhenVisible.md) — visibility callbacks.
- [RemoteView and Data Management](../grids/remoteview.md) — server-side paging and filtering.
- [Frontend Framework Overview](ui/readme.md) — the three client-side packages and how they fit together.