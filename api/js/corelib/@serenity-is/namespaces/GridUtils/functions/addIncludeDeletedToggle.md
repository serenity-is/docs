[@serenity-is/corelib](../../../../README.md) / [GridUtils](../README.md) / addIncludeDeletedToggle

# Function: addIncludeDeletedToggle()

> **addIncludeDeletedToggle**(`toolDiv`, `view`, `hint?`, `initial?`): `void`

Defined in: [src/ui/helpers/gridutils.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/gridutils.tsx)

Adds an "include deleted" toggle button that sets the IncludeDeleted
parameter on the view's submit requests.

## Parameters

### toolDiv

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

The toolbar element (or array-like of elements).

### view

[`IRemoteView`](../../../../interfaces/IRemoteView.md)\<`any`\>

The remote view.

### hint?

`string`

Optional tooltip text.

### initial?

`boolean`

Optional initial state.

## Returns

`void`
