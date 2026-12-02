[@serenity-is/corelib](../README.md) / QuickSearchInputOptions

# Interface: QuickSearchInputOptions

Defined in: [src/ui/datagrid/quicksearchinput.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L33)

Options for the [QuickSearchInput](../classes/QuickSearchInput.md) widget.

## Properties

### beforeSearch()?

> `optional` **beforeSearch**: (`args`) => `void`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L45)

Callback invoked before the search is executed.

#### Parameters

##### args

[`QuickSearchArgs`](QuickSearchArgs.md)

#### Returns

`void`

***

### fields?

> `optional` **fields**: [`QuickSearchField`](QuickSearchField.md)[]

Defined in: [src/ui/datagrid/quicksearchinput.tsx:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L39)

Optional list of fields the user can search within.

***

### filteredParentClass?

> `optional` **filteredParentClass**: `string`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L41)

CSS class added to the parent element when the search filters results.

***

### loadingParentClass?

> `optional` **loadingParentClass**: `string`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L37)

CSS class added to the parent element while a search is in progress.

***

### ~~onSearch()?~~

> `optional` **onSearch**: (`field`, `query`, `done`) => `void`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L43)

#### Parameters

##### field

`string`

##### query

`string`

##### done

(`found?`) => `void`

#### Returns

`void`

#### Deprecated

Prefer search

***

### search()?

> `optional` **search**: (`args`) => `void`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L47)

Callback that performs the actual search.

#### Parameters

##### args

[`QuickSearchArgs`](QuickSearchArgs.md)

#### Returns

`void`

***

### typeDelay?

> `optional` **typeDelay**: `number`

Defined in: [src/ui/datagrid/quicksearchinput.tsx:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/quicksearchinput.tsx#L35)

Delay in milliseconds before the search is triggered after typing stops.
