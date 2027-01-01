[@serenity-is/sleekgrid](../README.md) / IDataViewGroupingInfo

# Interface: IDataViewGroupingInfo

Defined in: [src/core/idataview.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/idataview.ts)

The grouping of the rows of a view, as much as the grid needs to know about it to render them.

## Properties

### displayTotalsRow?

> `optional` **displayTotalsRow**: `boolean` \| `"groupheader"`

Where the totals of a group of this level are shown: on a row of their own (`true`), on the row
of the group itself (`"groupheader"`), or not at all (`false`).
