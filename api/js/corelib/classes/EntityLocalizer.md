[@serenity-is/corelib](../README.md) / EntityLocalizer

# Class: EntityLocalizer

Defined in: [src/ui/dialogs/entitylocalizer.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx)

Manages the localization grid for an entity dialog, letting users edit
translations of localizable fields for each language.

## Constructors

### Constructor

> **new EntityLocalizer**(`opt`): `EntityLocalizer`

Creates a localizer and builds the localization grid.

#### Parameters

##### opt

[`EntityLocalizerOptions`](../interfaces/EntityLocalizerOptions.md)

Options for the localizer.

#### Returns

`EntityLocalizer`

## Properties

### grid

> `protected` **grid**: [`PropertyGrid`](PropertyGrid.md)

***

### lastValue

> `protected` **lastValue**: `any`

***

### pendingValue

> `protected` **pendingValue**: `any`

***

### targetLanguage

> `protected` **targetLanguage**: `HTMLSelectElement`

## Methods

### buttonClick()

> **buttonClick**(): `void`

Toggles localization mode and loads/saves localization values.

#### Returns

`void`

***

### clearValue()

> **clearValue**(): `void`

Clears pending and last localization values.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Destroys the localization grid.

#### Returns

`void`

***

### editSaveRequest()

> **editSaveRequest**(`req`): `void`

Adds pending localizations to a save request.

#### Parameters

##### req

[`SaveRequest`](../interfaces/SaveRequest.md)\<`any`\>

The save request to modify.

#### Returns

`void`

***

### getLocalizationGridValue()

> `protected` **getLocalizationGridValue**(): `any`

Returns the localization values from the grid, keyed by language and field.

#### Returns

`any`

The localization values.

***

### getPendingLocalizations()

> `protected` **getPendingLocalizations**(): `any`

Returns pending localizations grouped by language.

#### Returns

`any`

The pending localizations.

***

### hasPendingChanges()

> **hasPendingChanges**(): `boolean`

Whether there are translations that the user changed, and that are not saved yet.

#### Returns

`boolean`

True if there are any.

***

### isEnabled()

> **isEnabled**(): `boolean`

Whether the localization grid is enabled (there are localizable fields).

#### Returns

`boolean`

True when enabled.

***

### isLocalizationMode()

> `protected` **isLocalizationMode**(): `boolean`

Whether the dialog is currently in localization mode.

#### Returns

`boolean`

True when in localization mode.

***

### isLocalizationModeAndChanged()

> `protected` **isLocalizationModeAndChanged**(): `boolean`

Whether the localization values changed since the last save.

#### Returns

`boolean`

True when changed.

***

### loadLocalization()

> `protected` **loadLocalization**(): `void`

Loads localization values into the grid.

#### Returns

`void`

***

### mapSourceItem()

> `protected` **mapSourceItem**(`item`): [`PropertyItem`](../interfaces/PropertyItem.md)

Maps a source property item to the item used in the localization grid, using the
dialog supplied [EntityLocalizerOptions.mapSourceItem](../interfaces/EntityLocalizerOptions.md#mapsourceitem) callback. The callback
may return a modified item (e.g. with different permissions / insertable / updatable
flags, or `localizable: false` to skip it), or null/undefined to use the item as is.

#### Parameters

##### item

[`PropertyItem`](../interfaces/PropertyItem.md)

Source property item.

#### Returns

[`PropertyItem`](../interfaces/PropertyItem.md)

The item to use.

***

### recordLoaded()

> **recordLoaded**(): `void`

Loads the translations of the record that is just loaded, when they are what is shown.

#### Returns

`void`

***

### setLocalizationGridCurrentValues()

> `protected` **setLocalizationGridCurrentValues**(): `void`

Copies current field values into the localization grid as hints.

#### Returns

`void`

***

### setMode()

> **setMode**(`mode`): `void`

Applies the insert/update mode to the localization grid, so that insertable /
updatable flags and field level permissions are evaluated for the current operation.
The dialog calls this whenever the main property grid mode changes.

#### Parameters

##### mode

[`PropertyGridMode`](../enumerations/PropertyGridMode.md)

The property grid mode.

#### Returns

`void`

***

### updateInterface()

> **updateInterface**(): `void`

Updates the UI to reflect the current localization mode.

#### Returns

`void`
