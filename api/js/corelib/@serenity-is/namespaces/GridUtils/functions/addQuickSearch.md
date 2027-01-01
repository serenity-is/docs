[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / addQuickSearch

# Function: addQuickSearch()

> **addQuickSearch**(`options`): [`QuickSearchInput`](../../../../classes/QuickSearchInput.md)

Defined in: [src/ui/helpers/gridutils.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx)

Adds a quick search input to a container and wires it to the given view. Its element has the `has-custom-search`
class when it does not search the view by itself, e.g. as it has a `search` option.

## Parameters

### options

`object`

The quick search options.

#### beforeSearch()?

(`args`) => `void`

##### Parameters

###### args

[`QuickSearchArgs`](../../../../interfaces/QuickSearchArgs.md)

##### Returns

`void`

#### container

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

#### fields?

[`QuickSearchField`](../../../../interfaces/QuickSearchField.md)[]

#### search()?

(`args`) => `void`

##### Parameters

###### args

[`QuickSearchArgs`](../../../../interfaces/QuickSearchArgs.md)

##### Returns

`void`

#### view?

[`IRemoteView`](../../../../interfaces/IRemoteView.md)\<`any`\>

## Returns

[`QuickSearchInput`](../../../../classes/QuickSearchInput.md)

The created QuickSearchInput widget.
