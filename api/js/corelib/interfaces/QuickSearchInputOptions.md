[@serenity-is/corelib](../README.md) / QuickSearchInputOptions

# Interface: QuickSearchInputOptions

Defined in: [src/ui/datagrid/quicksearchinput.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx)

Options for the [QuickSearchInput](../classes/QuickSearchInput.md) widget.

## Properties

### beforeSearch()?

> `optional` **beforeSearch**: (`args`) => `void`

Callback invoked before the search is executed.

#### Parameters

##### args

[`QuickSearchArgs`](QuickSearchArgs.md)

#### Returns

`void`

***

### fields?

> `optional` **fields**: [`QuickSearchField`](QuickSearchField.md)[]

Optional list of fields the user can search within.

***

### filteredParentClass?

> `optional` **filteredParentClass**: `string`

CSS class added to the parent element when the search filters results.

***

### loadingParentClass?

> `optional` **loadingParentClass**: `string`

CSS class added to the parent element while a search is in progress.

***

### ~~onSearch()?~~

> `optional` **onSearch**: (`field`, `query`, `done`) => `void`

#### Deprecated

Prefer search

#### Parameters

##### field

[`QuickSearchArgs`](QuickSearchArgs.md)\[`"field"`\]

##### query

[`QuickSearchArgs`](QuickSearchArgs.md)\[`"query"`\]

##### done

[`QuickSearchArgs`](QuickSearchArgs.md)\[`"done"`\]

#### Returns

`void`

***

### search()?

> `optional` **search**: (`args`) => `void`

Callback that performs the actual search.

#### Parameters

##### args

[`QuickSearchArgs`](QuickSearchArgs.md)

#### Returns

`void`

***

### typeDelay?

> `optional` **typeDelay**: `number`

Delay in milliseconds before the search is triggered after typing stops.
