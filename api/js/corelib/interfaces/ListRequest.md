[@serenity-is/corelib](../README.md) / ListRequest

# Interface: ListRequest

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Request DTO for `List` handlers (grid data source).
Supports paging, sorting, filtering and column selection.

## Extends

- [`ServiceRequest`](ServiceRequest.md)

## Properties

### Aggregates?

> `optional` **Aggregates**: [`AggregateBy`](AggregateBy.md)[]

Values to calculate from all the rows the request matches, and not only from the returned page, e.g. the sum of a field.
They are returned in [ListResponse.Aggregates](ListResponse.md#aggregates). A handler that doesn't support aggregates ignores this.

***

### ColumnSelection?

> `optional` **ColumnSelection**: [`ColumnSelection`](../enumerations/ColumnSelection.md)

Preset that controls which columns are returned. See [ColumnSelection](../enumerations/ColumnSelection.md).

***

### ContainsField?

> `optional` **ContainsField**: `string`

When set, `ContainsText` is applied only to this field instead of all searchable fields.

***

### ContainsText?

> `optional` **ContainsText**: `string`

Quick-search text applied across searchable fields (or [ContainsField](#containsfield) when specified).

***

### Criteria?

> `optional` **Criteria**: `any`[]

Advanced filter criteria tree (Serenity `Criteria` format: `[field, op, value]` or nested `["and", [...]]`).

***

### DistinctFields?

> `optional` **DistinctFields**: `string`[]

Fields to apply `DISTINCT` on (server-dependent).

***

### EqualityFilter?

> `optional` **EqualityFilter**: `any`

Simple equality filter map, e.g. `{ Status: 1 }`. Combined with `Criteria` via AND.

***

### ExcludeColumns?

> `optional` **ExcludeColumns**: `string`[]

Explicit deny-list of columns to exclude.

***

### ExcludeEntities?

> `optional` **ExcludeEntities**: `boolean`

When true no entities are returned, only what is calculated from them, like the total count and the aggregates.

***

### ExcludeTotalCount?

> `optional` **ExcludeTotalCount**: `boolean`

When true the server may skip computing `TotalCount` for performance.

***

### ExportColumns?

> `optional` **ExportColumns**: `string`[]

Columns to export when `List` is used for export; defaults to visible columns.

***

### GroupBy?

> `optional` **GroupBy**: [`GroupBy`](GroupBy.md)[]

Fields to group the rows by for the aggregates, the outermost first, so they are also calculated for each group.

***

### IncludeColumns?

> `optional` **IncludeColumns**: `string`[]

Explicit allow-list of columns to include (overrides `ColumnSelection`).

***

### IncludeDeleted?

> `optional` **IncludeDeleted**: `boolean`

When true, soft-deleted rows are included in results.

***

### IncludeMore?

> `optional` **IncludeMore**: `boolean`

When true, request whether more records are available beyond the returned page.

***

### Localize?

> `optional` **Localize**: `string`

Language ID for localized field selection (e.g. `"en"`, `"tr"`).

***

### Skip?

> `optional` **Skip**: `number`

Number of records to skip (offset) for paging.

***

### Sort?

> `optional` **Sort**: `string`[]

Sort expressions, e.g. `["Name ASC", "Age DESC"]`.

***

### Take?

> `optional` **Take**: `number`

Maximum number of records to take (page size). Omit or 0 for server default.

***

### TimeZone?

> `optional` **TimeZone**: `string`

The time zone of the user, an IANA one like `Europe/Istanbul`, as `Intl.DateTimeFormat().resolvedOptions().timeZone`
gives. It tells where the days start for the intervals of `GroupBy`, so the dates and times of the fields that are UTC
are grouped by the days the user sees. It doesn't change the filters, or the dates that are returned.
