[@serenity-is/corelib](../README.md) / PropertyGridOptions

# Interface: PropertyGridOptions

Defined in: [src/ui/widgets/propertygrid.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx)

Options for configuring a [PropertyGrid](../classes/PropertyGrid.md).

## Properties

### deferInit?

> `optional` **deferInit**: `boolean`

Asks the editors whose classes support both (see Widget.isDeferredInit) to defer their initialization (true), e.g. to
load their lookups asynchronously, which a form that defers its own sets, or to initialize in their constructors
(false); [PropertyGrid.getEditorsLoading](../classes/PropertyGrid.md#geteditorsloading) waits for the ones that defer it.

***

### idPrefix?

> `optional` **idPrefix**: `string`

Optional id prefix used for field element ids.

***

### items

> **items**: [`PropertyItem`](PropertyItem.md)[]

The property items to render as fields.

***

### labelPlacement?

> `optional` **labelPlacement**: `"top"` \| `"side"`

Where the labels of the fields are: "side", beside the editors, or "top", over them, which suits a form whose
fields are in columns. Without it, `PropertyGrid.defaultOptions.labelPlacement` applies. A dialog passes the one
of its form, see `LabelPlacementAttribute`.

***

### localTextPrefix?

> `optional` **localTextPrefix**: `string`

Optional local text prefix used to localize captions and hints.

***

### mode?

> `optional` **mode**: [`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The grid mode; defaults to [PropertyGridMode.insert](../enumerations/PropertyGridMode.md#insert).

***

### value?

> `optional` **value**: `any`

Optional initial value to load into the editors.
