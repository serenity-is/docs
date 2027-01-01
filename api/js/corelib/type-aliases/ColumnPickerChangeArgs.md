[@serenity-is/corelib](../README.md) / ColumnPickerChangeArgs

# Type Alias: ColumnPickerChangeArgs

> **ColumnPickerChangeArgs** = `object`

Defined in: [src/ui/datagrid/columnpickerdialog.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/datagrid/columnpickerdialog.tsx)

Arguments passed to the column picker change callback when columns are
toggled, reordered, or restored to defaults.

## Properties

### reorderedColumns

> **reorderedColumns**: `boolean`

Whether columns were reordered.

***

### restoredDefaults

> **restoredDefaults**: `boolean`

Whether the default column order/visibility was restored.

***

### toggledColumns

> **toggledColumns**: `Column`[]

Columns whose visibility was toggled.
