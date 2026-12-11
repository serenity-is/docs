# Unreleased

These notes collect the changes since 10.14.0 until the next release.

## Expandable Row Details in Grids (StartSharp)

The rows of a grid can now be expanded to show details under them. The Orders page of the Northwind sample shows the lines, the totals and the shipping address of an order this way:

![An order of the order grid expanded, with its lines, totals and shipping address under its row](img/unreleased/row-details.png)

It is the new `RowDetailsMixin` of Pro.Extensions. A grid gives a `render` function that returns the details of a record, and gets a column of expand buttons:

```tsx
protected override autoRegisteringPlugin(args: AutoRegisterArgs): void {
    super.autoRegisteringPlugin(args);

    if (args.pluginType === RowDetailsMixin) {
        const options = args.options as Partial<RowDetailsMixinOptions<OrderRow>>;
        options.render = OrderRowDetails;
    }
}
```

- **Details can be loaded on demand.** `render` may return a promise, e.g. after a service call. The row opens when the details are ready, at their final height, so the rows below move only once.
- **Details follow their record.** They stay with it when the grid is sorted, filtered, grouped or refreshed, and they are not selected or counted as records.
- **Keyboard.** `+` expands and `-` collapses the active row, and Space toggles it, as for group rows. In a grid with row check boxes, Space still checks the row.
- **Full width.** With the `bodyScroller` option of the grid, the details span the whole grid, over the pinned columns.
- **All views.** It works with paged grids, and with the infinite and virtual scroll views. The new **Infinite & Virtual Scroll** page under Advanced Samples / Grids has a switch to try each.

See [Expandable Row Details](../startsharp/features/row-details.md) for the options and the methods.

Grids that give no `render` are not affected. Card views do not show the details yet.

## Other Improvements

- **Custom rows in RemoteView.** A handler of `onRecalcRows` can add rows of its own to a view by marking them with the new `ICustomViewRow` interface. Such rows have their own metadata, and no id or stripe (@serenity-is/corelib).
- **Rows between the records of a virtual scroll view.** `VirtualScrollView` has a `rowInsertsProvider` that returns rows to show after some records, and `updateRowInserts()` to apply a change (Pro.Extensions).

## Breaking Changes and Upgrading

There are no breaking changes so far.

To enable row details in an existing StartSharp project, add this to `Modules/Common/script-init/autoregister-init.ts`, and `RowDetailsMixin` to its import from `@serenity-is/pro.extensions`:

```ts
RowDetailsMixin.enableAutoRegister(args => {
    shouldAutoRegister(args);
});
```
