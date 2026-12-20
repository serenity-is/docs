[@serenity-is/corelib](../../../../README.md) / [UtilityColumns](../README.md) / getDisplayName

# Function: getDisplayName()

> **getDisplayName**(`column`): `string`

Defined in: [src/ui/helpers/utilitycolumns.tsx:57](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/utilitycolumns.tsx#L57)

Gets the text that identifies a column to the user in places like the column picker.
For a utility column, the name is often blank, so this falls back to its tooltip,
then to a symbol for the known ones, and then to its id without the underscores.
For other columns it is the name, the tooltip or the id. The names of the groups that the column is in come before
its name, e.g. "Shipping / City", as two groups can have columns with the same name.

## Parameters

### column

`Column`

The column to get the display name of.

## Returns

`string`

The display name, or an empty string if the column is null.
