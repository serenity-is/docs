[@serenity-is/corelib](../README.md) / DateTimeEditorOptions

# Interface: DateTimeEditorOptions

Defined in: [src/ui/editors/datetimeeditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx)

Options for the [DateTimeEditor](../classes/DateTimeEditor.md).

## Properties

### defaultHour?

> `optional` **defaultHour**: `number`

The hour the calendar starts with when there is no value, e.g. 0. Default is 12.

***

### endHour?

> `optional` **endHour**: `any`

Ending hour for the time select (0-23).

***

### inputOnly?

> `optional` **inputOnly**: `boolean`

Whether to render as a plain input without picker UI.

***

### intervalMinutes?

> `optional` **intervalMinutes**: `any`

Interval in minutes between time options.

***

### maxValue?

> `optional` **maxValue**: `string`

Maximum allowed date-time as an ISO string.

***

### minValue?

> `optional` **minValue**: `string`

Minimum allowed date-time as an ISO string.

***

### seconds?

> `optional` **seconds**: `boolean`

Whether to include seconds in the time picker.

***

### sqlMinMax?

> `optional` **sqlMinMax**: `boolean`

Whether to apply SQL min/max date bounds.

***

### startHour?

> `optional` **startHour**: `any`

Starting hour for the time select (0-23).

***

### useUtc?

> `optional` **useUtc**: `boolean`

Whether to store and display values in UTC.

***

### yearRange?

> `optional` **yearRange**: `string`

Year range for the date picker (e.g. "-100:+50").
