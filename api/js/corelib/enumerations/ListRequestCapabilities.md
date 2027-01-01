[@serenity-is/corelib](../README.md) / ListRequestCapabilities

# Enumeration: ListRequestCapabilities

Defined in: [src/base/servicetypes.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/servicetypes.ts)

Specifies the capabilities of a list request handler.

## Enumeration Members

### AggregateOptions

> **AggregateOptions**: `983040`

Combined aggregate, group, entity exclusion and time zone options. Only the entity exclusion is in ListHandler,
and all of them are in ProListHandler.

***

### Aggregates

> **Aggregates**: `65536`

The handler calculates Aggregates from all the rows the request matches.

***

### Baseline

> **Baseline**: `327679`

Stable baseline for current ListRequest capabilities. Do not add future capabilities
to this value; they require explicit opt-in.

***

### ColumnOptions

> **ColumnOptions**: `1792`

Combined column-selection, include-column, and exclude-column options.

***

### ColumnSelection

> **ColumnSelection**: `256`

The source applies ColumnSelection.

***

### ContainsField

> **ContainsField**: `2`

The source applies ContainsField together with ContainsText.

***

### ContainsText

> **ContainsText**: `1`

The source applies ContainsText.

***

### Criteria

> **Criteria**: `8`

The source applies Criteria.

***

### DistinctFields

> **DistinctFields**: `2048`

The source applies DistinctFields.

***

### EqualityFilter

> **EqualityFilter**: `4`

The source applies EqualityFilter.

***

### ExcludeColumns

> **ExcludeColumns**: `1024`

The source applies ExcludeColumns.

***

### ExcludeEntities

> **ExcludeEntities**: `262144`

The handler honors ExcludeEntities.

***

### ExcludeTotalCount

> **ExcludeTotalCount**: `16384`

The source honors ExcludeTotalCount.

***

### ExportColumns

> **ExportColumns**: `4096`

The source applies ExportColumns.

***

### FilteringOptions

> **FilteringOptions**: `15`

Combined text-search, equality-filter, and criteria options.

***

### GroupBy

> **GroupBy**: `131072`

The handler calculates the aggregates of the groups of GroupBy.

***

### IncludeColumns

> **IncludeColumns**: `512`

The source applies IncludeColumns.

***

### IncludeDeleted

> **IncludeDeleted**: `128`

The source applies IncludeDeleted.

***

### IncludeMore

> **IncludeMore**: `32768`

The handler supports the IncludeMore request option.

***

### ListHandler

> **ListHandler**: `327679`

The capabilities of ListRequestHandler itself, without the behaviors of Serenity.Pro.Extensions. Currently
equivalent to Baseline. May include capabilities added to it in the future.

***

### Localize

> **Localize**: `8192`

The source applies Localize.

***

### None

> **None**: `0`

No ListRequest properties are supported.

***

### PagingOptions

> **PagingOptions**: `49248`

Combined paging options, including the IncludeMore option.

***

### ProListHandler

> **ProListHandler**: `1048575`

The capabilities of ListRequestHandler with the behaviors of Serenity.Pro.Extensions, which are the ones of
ListHandler and AggregateOptions. May include capabilities added to them in the future.

***

### Skip

> **Skip**: `32`

The source applies Skip.

***

### Sort

> **Sort**: `16`

The source applies sorting.

***

### SourceAdapter

> **SourceAdapter**: `1034367`

Capabilities supported by the in-memory list request source adapter by default.

***

### Take

> **Take**: `64`

The source applies Take.

***

### TimeZone

> **TimeZone**: `524288`

The handler groups the dates by the days of the TimeZone of the request.
