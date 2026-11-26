[@serenity-is/corelib](../../../README.md) / UtilityColumns

# UtilityColumns

Helpers for the utility columns of a grid, which are the columns the framework adds for its own
purposes, like the checkbox column of [GridRowSelectionMixin](../../../classes/GridRowSelectionMixin.md), rather than showing data.
The id of a utility column starts and ends with two underscores, like `__select__`.

The functions are meant to be overridable by assigning to them, e.g. `UtilityColumns.isExportable = ...`.
They call each other through the namespace, so an override of one is also used by the others.

## Variables

- [actionsId](variables/actionsId.md)
- [idAffix](variables/idAffix.md)
- [radioId](variables/radioId.md)
- [selectId](variables/selectId.md)

## Functions

- [getDisplayName](functions/getDisplayName.md)
- [isExportable](functions/isExportable.md)
- [isUtility](functions/isUtility.md)
