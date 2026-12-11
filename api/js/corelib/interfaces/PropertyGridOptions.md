[@serenity-is/corelib](../README.md) / PropertyGridOptions

# Interface: PropertyGridOptions

Defined in: [src/ui/widgets/propertygrid.tsx:1143](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1143)

Options for configuring a [PropertyGrid](../classes/PropertyGrid.md).

## Properties

### deferInit?

> `optional` **deferInit**: `boolean`

Defined in: [src/ui/widgets/propertygrid.tsx:1159](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1159)

Asks the editors whose classes support both (see Widget.isDeferredInit) to defer their initialization (true), e.g. to
load their lookups asynchronously, which a form that defers its own sets, or to initialize in their constructors
(false); [PropertyGrid.getEditorsLoading](../classes/PropertyGrid.md#geteditorsloading) waits for the ones that defer it.

***

### idPrefix?

> `optional` **idPrefix**: `string`

Defined in: [src/ui/widgets/propertygrid.tsx:1145](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1145)

Optional id prefix used for field element ids.

***

### items

> **items**: [`PropertyItem`](PropertyItem.md)[]

Defined in: [src/ui/widgets/propertygrid.tsx:1147](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1147)

The property items to render as fields.

***

### labelPlacement?

> `optional` **labelPlacement**: `"top"` \| `"side"`

Defined in: [src/ui/widgets/propertygrid.tsx:1165](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1165)

Where the labels of the fields are: "side", beside the editors, or "top", over them, which suits a form whose
fields are in columns. Without it, `PropertyGrid.defaultOptions.labelPlacement` applies. A dialog passes the one
of its form, see `LabelPlacementAttribute`.

***

### localTextPrefix?

> `optional` **localTextPrefix**: `string`

Defined in: [src/ui/widgets/propertygrid.tsx:1149](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1149)

Optional local text prefix used to localize captions and hints.

***

### mode?

> `optional` **mode**: [`PropertyGridMode`](../enumerations/PropertyGridMode.md)

Defined in: [src/ui/widgets/propertygrid.tsx:1153](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1153)

The grid mode; defaults to [PropertyGridMode.insert](../enumerations/PropertyGridMode.md#insert).

***

### value?

> `optional` **value**: `any`

Defined in: [src/ui/widgets/propertygrid.tsx:1151](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/propertygrid.tsx#L1151)

Optional initial value to load into the editors.
