[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / addQuickSearchInputCustom

# Function: ~~addQuickSearchInputCustom()~~

> **addQuickSearchInputCustom**(`container`, `search`, `fields?`): [`QuickSearchInput`](../../../../classes/QuickSearchInput.md)

Defined in: [src/ui/helpers/gridutils.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx)

## Parameters

### container

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The container element (or array-like of elements).

### search

(`field`, `query`, `done`) => `void`

The custom search handler.

### fields?

[`QuickSearchField`](../../../../interfaces/QuickSearchField.md)[]

Optional quick search fields.

## Returns

[`QuickSearchInput`](../../../../classes/QuickSearchInput.md)

The created QuickSearchInput widget.

## Deprecated

use addQuickSearch with named args
Adds a quick search input with a custom search handler.
