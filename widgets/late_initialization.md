# Late Initialization

A widget normally does all its work in its constructor: a grid creates its toolbar, view, columns and quick filters,
a dialog its toolbar, tabs and form. That has two costs.

- **The base constructor calls the overrides of a subclass before the subclass is constructed.** A field of the
  subclass, e.g. `readonly title = "Orders"`, has no value yet when `getInitialTitle()` or `getButtons()` reads it
  from the base constructor.
- **The constructor can't wait.** A grid or a dialog needs its columns or form before it can build itself, so when they
  are not loaded yet, they are loaded with a blocking request, which freezes the page until it returns. Lookup editors
  do the same with their lookups.

A widget class can initialize *late* instead:

```ts
export class OrderGrid extends EntityGrid<OrderRow> {
    static override lateInit = true;
    // ...
}
```

Its constructor then only takes the props and the element, and the work of the constructor runs in
`lateInitialize()`, once all the constructors are done, where it may wait. Grids, entity dialogs and property dialogs
load their columns or form asynchronously there, and the lookup editors of their forms load their lookups
asynchronously too.

## When Is It Initialized?

The ones that create widgets start the initialization by calling `init()`: JSX, `Widget.create`, `gridPageInit`, and
the dialogs that a grid opens. A widget created with `new` and never inited is initialized at the next microtask.

`init()` returns at once, so a late widget may not be fully initialized when it does. What runs before the first wait
is done by then, e.g. the toolbar and the view of a grid, but not what needs the columns or the form. The code that
needs it all waits for `initAsync()`, which runs the initialization once and resolves when it is done:

```ts
export default async () => {
    // the quick filters of the grid are there once it is initialized
    const orderGrid = await gridPageInit(ProOrderGrid).initAsync();
    orderGrid.set_shippingState(1);
}
```

`init()` keeps returning the widget, so chains like `new PropertyGrid({ ... }).init()` work as before.

The methods that are usually called right after creating a widget wait for it themselves:

- `loadByIdAndOpenDialog`, `loadEntityAndOpenDialog`, `loadNewAndOpenDialog` and `dialogOpen` of a dialog load and
  open it once it is initialized, so opening a dialog doesn't change.
- `refresh()` of a grid does nothing until it is initialized, as the grid loads its rows then anyway.
- `setEquality` and the view of a grid can be used at once, as the view is created before the columns.

## What the Base Classes Do

| Class | Before the first wait (in `init()`) | Then |
|---|---|---|
| `DataGrid`, `EntityGrid` | contents, title, toolbar, view | columns (`getPropertyItemsDataAsync`), quick filters, filter bar, `afterInit`, restoring the settings, then the first load |
| `EntityDialog` | contents, validator, tabs, toolbar | form (`getPropertyItemsDataAsync`), localizer, the lookups of its editors, `afterInit` |
| `PropertyDialog` | contents, validator, tabs, toolbar | form, the lookups of its editors, its initial entity, `afterInit` |

`propertyItemsReady` and `afterInit` may return a promise in a late class, which is waited for, so they can be async:

```ts
protected override async afterInit() {
    await super.afterInit();
    const lookup = await ProductRow.getLookupAsync();
    // ...
}
```

`BaseDialog.onAfterInit` is raised when the initialization of a dialog is done, and `DataGrid.onAfterInit` once the
columns of a grid are created, before its `afterInit`, as before.

To initialize something of your own late, override `lateInitialize()`, call the base first, and do the work after it:

```ts
export class MyPanel extends Widget<MyPanelOptions> {
    static override lateInit = true;
    private readonly pageSize = 20;

    protected override async lateInitialize() {
        await super.lateInitialize();
        const data = await MyService.List({ Take: this.pageSize });
        // ...
    }
}
```

## Moving the Code of a Constructor

A class that initializes late moves the code of its constructor to `lateInitialize()`, after the base:

```ts
protected override async lateInitialize() {
    await super.lateInitialize();   // the work of the base: contents, toolbar, form or columns, afterInit
    // what the constructor did; the fields and the form or columns are all there now
}
```

In a dialog or a grid, `afterInit()` is usually the better place, e.g. for `this.form.CustomerID.change(...)`: it runs
once the form or the columns are there, and may be async.

A class that has to work both ways, e.g. a base class whose subclasses may or may not initialize late, or an editor that
initializes late only when it is asked, calls the same method from its constructor when it doesn't initialize late, and
from `lateInitialize()` when it does:

```ts
constructor(props: MyEditorOptions) {
    super(props);
    if (!this.usesLateInit)
        this.initMyPart();               // where the code of the constructor ran before
}

protected override async lateInitialize() {
    await super.lateInitialize();
    this.initMyPart();
}
```

`DataGrid` and `LookupEditor` do so. `afterInit()` is not such a method for code that reads the fields of the class:
when it doesn't initialize late, the base constructor calls `afterInit()` before the fields of the subclass have their
values.

## Editors in a Late Form

An editor that can initialize late does so only when its creator asks for it with the `lateInit` prop, as the code that
creates an editor itself usually expects it to have its items right away. The form of a late dialog asks its editors,
and waits for them before it loads an entity, so the values of the entity find their items.

`LookupEditor` can: in the form of a late dialog it loads its lookup with `getLookupAsync()`, and then its items as
`updateItems()` does. Anywhere else, e.g. in a quick filter or a dialog that initializes in its constructor, it works
as before.

## Subclasses Written Before

Only the `lateInit` of a class itself counts, not the one it inherits. A subclass that was written for a base class
that initialized in its constructor may read a property grid or the items of an editor right after its constructor
runs, so it keeps initializing in its constructor until it says otherwise:

```ts
class CustomerEditor extends LookupEditor {
    // initializes in its constructor, though LookupEditor can initialize late
}

class CustomerEditor2 extends LookupEditor {
    static override lateInit = true;
}
```

An application whose widgets all support it can make an inherited `lateInit` count too, in its script init:

```ts
Widget.inheritLateInit = true;
```

## Moving From useAsync and deferRender

- `useAsync()` of `DataGrid`, `EntityDialog` and `PropertyDialog` loaded the columns or the form asynchronously, but
  nothing waited for them, e.g. a `refresh` or a `loadResponse` that came before them found no columns or form. It is
  deprecated: replace the override with `static override lateInit = true`.
- `deferRender()` of `Widget` is removed. It moved `renderContents()` from the constructor to `init()`, which `lateInit`
  does too, with the rest of the constructor work.
- `syncOrAsyncThen` is still there for the classes that initialize in their constructors.

## See Also

- [Widget Class](widget_class.md)
- [Widget (API reference)](../api/js/corelib/classes/Widget.md)
