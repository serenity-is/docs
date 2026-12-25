[@serenity-is/corelib](../README.md) / PagingRowRange

# Interface: PagingRowRange

Defined in: [src/slick/iremoteview.ts:306](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L306)

The rows a pager tells of, by their numbers, when the view shows a range of them instead of a page of
them, e.g. the rows it has loaded, or the ones in the viewport of the grid.

## Properties

### from

> **from**: `number`

Defined in: [src/slick/iremoteview.ts:308](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L308)

The number of the first row shown, starting from 1.

***

### to

> **to**: `number`

Defined in: [src/slick/iremoteview.ts:310](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L310)

The number of the last row shown, starting from 1.

***

### total?

> `optional` **total**: `number`

Defined in: [src/slick/iremoteview.ts:312](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/slick/iremoteview.ts#L312)

The number of all the rows, which is not set when it is not known.
