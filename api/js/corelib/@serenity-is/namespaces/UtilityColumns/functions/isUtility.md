[@serenity-is/corelib](../../../../README.md) / [UtilityColumns](../README.md) / isUtility

# Function: isUtility()

> **isUtility**(`column`): `boolean`

Defined in: [src/ui/helpers/utilitycolumns.tsx:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/utilitycolumns.tsx#L33)

Checks if a column is a utility column, which means its id starts and ends with `__`,
like `__select__`, `__radio__` or `__actions__`.

## Parameters

### column

`Column`

The column to check.

## Returns

`boolean`

True if the column is a utility column, otherwise false.
