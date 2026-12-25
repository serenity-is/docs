[@serenity-is/corelib](../README.md) / DateTimeEditorOptions

# Interface: DateTimeEditorOptions

Defined in: [src/ui/editors/datetimeeditor.tsx:543](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L543)

Options for the [DateTimeEditor](../classes/DateTimeEditor.md).

## Properties

### defaultHour?

> `optional` **defaultHour**: `number`

Defined in: [src/ui/editors/datetimeeditor.tsx:549](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L549)

The hour the calendar starts with when there is no value, e.g. 0. Default is 12.

***

### endHour?

> `optional` **endHour**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:547](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L547)

Ending hour for the time select (0-23).

***

### inputOnly?

> `optional` **inputOnly**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:563](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L563)

Whether to render as a plain input without picker UI.

***

### intervalMinutes?

> `optional` **intervalMinutes**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:551](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L551)

Interval in minutes between time options.

***

### maxValue?

> `optional` **maxValue**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:555](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L555)

Maximum allowed date-time as an ISO string.

***

### minValue?

> `optional` **minValue**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:553](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L553)

Minimum allowed date-time as an ISO string.

***

### seconds?

> `optional` **seconds**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:561](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L561)

Whether to include seconds in the time picker.

***

### sqlMinMax?

> `optional` **sqlMinMax**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:565](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L565)

Whether to apply SQL min/max date bounds.

***

### startHour?

> `optional` **startHour**: `any`

Defined in: [src/ui/editors/datetimeeditor.tsx:545](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L545)

Starting hour for the time select (0-23).

***

### useUtc?

> `optional` **useUtc**: `boolean`

Defined in: [src/ui/editors/datetimeeditor.tsx:559](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L559)

Whether to store and display values in UTC.

***

### yearRange?

> `optional` **yearRange**: `string`

Defined in: [src/ui/editors/datetimeeditor.tsx:557](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/datetimeeditor.tsx#L557)

Year range for the date picker (e.g. "-100:+50").
