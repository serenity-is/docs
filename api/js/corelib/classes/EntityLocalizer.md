[@serenity-is/corelib](../README.md) / EntityLocalizer

# Class: EntityLocalizer

Defined in: [src/ui/dialogs/entitylocalizer.tsx:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L43)

Manages the localization grid for an entity dialog, letting users edit
translations of localizable fields for each language.

## Constructors

### Constructor

> **new EntityLocalizer**(`opt`): `EntityLocalizer`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:58](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L58)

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

Defined in: [src/ui/dialogs/entitylocalizer.tsx:45](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L45)

***

### lastValue

> `protected` **lastValue**: `any`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:47](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L47)

***

### pendingValue

> `protected` **pendingValue**: `any`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:46](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L46)

***

### targetLanguage

> `protected` **targetLanguage**: `HTMLSelectElement`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L48)

## Methods

### buttonClick()

> **buttonClick**(): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:254](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L254)

Toggles localization mode and loads/saves localization values.

#### Returns

`void`

***

### clearValue()

> **clearValue**(): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:168](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L168)

Clears pending and last localization values.

#### Returns

`void`

***

### destroy()

> **destroy**(): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:158](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L158)

Destroys the localization grid.

#### Returns

`void`

***

### editSaveRequest()

> **editSaveRequest**(`req`): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:360](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L360)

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

Defined in: [src/ui/dialogs/entitylocalizer.tsx:343](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L343)

Returns the localization values from the grid, keyed by language and field.

#### Returns

`any`

The localization values.

***

### getPendingLocalizations()

> `protected` **getPendingLocalizations**(): `any`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:371](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L371)

Returns pending localizations grouped by language.

#### Returns

`any`

The pending localizations.

***

### hasPendingChanges()

> **hasPendingChanges**(): `boolean`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:247](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L247)

Whether there are translations that the user changed, and that are not saved yet.

#### Returns

`boolean`

True if there are any.

***

### isEnabled()

> **isEnabled**(): `boolean`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:189](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L189)

Whether the localization grid is enabled (there are localizable fields).

#### Returns

`boolean`

True when enabled.

***

### isLocalizationMode()

> `protected` **isLocalizationMode**(): `boolean`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:219](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L219)

Whether the dialog is currently in localization mode.

#### Returns

`boolean`

True when in localization mode.

***

### isLocalizationModeAndChanged()

> `protected` **isLocalizationModeAndChanged**(): `boolean`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:227](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L227)

Whether the localization values changed since the last save.

#### Returns

`boolean`

True when changed.

***

### loadLocalization()

> `protected` **loadLocalization**(): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:271](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L271)

Loads localization values into the grid.

#### Returns

`void`

***

### mapSourceItem()

> `protected` **mapSourceItem**(`item`): [`PropertyItem`](../interfaces/PropertyItem.md)

Defined in: [src/ui/dialogs/entitylocalizer.tsx:201](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L201)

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

Defined in: [src/ui/dialogs/entitylocalizer.tsx:177](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L177)

Loads the translations of the record that is just loaded, when they are what is shown.

#### Returns

`void`

***

### setLocalizationGridCurrentValues()

> `protected` **setLocalizationGridCurrentValues**(): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:318](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L318)

Copies current field values into the localization grid as hints.

#### Returns

`void`

***

### setMode()

> **setMode**(`mode`): `void`

Defined in: [src/ui/dialogs/entitylocalizer.tsx:211](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L211)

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

Defined in: [src/ui/dialogs/entitylocalizer.tsx:397](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/dialogs/entitylocalizer.tsx#L397)

Updates the UI to reflect the current localization mode.

#### Returns

`void`
