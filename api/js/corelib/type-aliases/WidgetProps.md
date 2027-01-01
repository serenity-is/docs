[@serenity-is/corelib](../README.md) / WidgetProps

# Type Alias: WidgetProps\<P\>

> **WidgetProps**\<`P`\> = `object` & [`SNoInfer`](SNoInfer.md)\<`P`\>

Defined in: [src/ui/widgets/widgetutils.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/widgets/widgetutils.ts)

Props accepted by all widgets, including the target element and common
element attributes.

## Type Parameters

### P

`P`

The widget's specific options type.

## Properties

### class?

> `optional` **class**: `string`

Optional CSS class(es) for the widget's DOM node.

***

### deferInit?

> `optional` **deferInit**: `boolean`

Asks a widget whose class has `Attributes.deferInit("optional")` to defer its initialization (true), or to
initialize in its constructor (false), as its creator can wait for it, e.g. a form that defers its own, or
can't. The other classes ignore it, see Widget.isDeferredInit.

***

### element?

> `optional` **element**: ((`el`) => `void`) \| `HTMLElement` \| `ArrayLike`\<`HTMLElement`\> \| `string`

The element to bind the widget to, as an element, array-like, selector
 or a callback that receives the created element.

***

### id?

> `optional` **id**: `string`

Optional id for the widget's DOM node.
