[@serenity-is/corelib](../README.md) / DateTimeEditorOptions

# Interface: DateTimeEditorOptions

Defined in: [src/ui/editors/datetimeeditor.tsx:554](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L554)

Options for the [DateTimeEditor](../classes/DateTimeEditor.md).

## Properties

### defaultHour?

> `optional` **defaultHour**: `number`

Defined in: [src/ui/editors/datetimeeditor.tsx:560](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L560)

The hour the calendar starts with when there is no value, e.g. 0. Default is 12.

***

### endHour?

> `optional` **endHour**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:558](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L558)

Ending hour for the time select (0-23).

***

### inputOnly?

> `optional` **inputOnly**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:574](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L574)

Whether to render as a plain input without picker UI.

***

### intervalMinutes?

> `optional` **intervalMinutes**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:562](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L562)

Interval in minutes between time options.

***

### maxValue?

> `optional` **maxValue**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:566](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L566)

Maximum allowed date-time as an ISO string.

***

### minValue?

> `optional` **minValue**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:564](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L564)

Minimum allowed date-time as an ISO string.

***

### seconds?

> `optional` **seconds**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:572](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L572)

Whether to include seconds in the time picker.

***

### sqlMinMax?

> `optional` **sqlMinMax**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:576](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L576)

Whether to apply SQL min/max date bounds.

***

### startHour?

> `optional` **startHour**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:556](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L556)

Starting hour for the time select (0-23).

***

### useUtc?

> `optional` **useUtc**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:570](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L570)

Whether to store and display values in UTC.

***

### yearRange?

> `optional` **yearRange**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:568](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L568)

Year range for the date picker (e.g. "-100:+50").
