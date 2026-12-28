[@serenity-is/corelib](../README.md) / AutoNumeric

# Class: AutoNumeric

Defined in: [src/ui/editors/autonumeric.ts:1019](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1019)

A jQuery-independent port of the autoNumeric library for formatting numeric inputs.

## Constructors

### Constructor

> **new AutoNumeric**(): `AutoNumeric`

#### Returns

`AutoNumeric`

## Properties

### allowedSettingKeys

> `readonly` `static` **allowedSettingKeys**: `Set`\<`string`\>

Defined in: [src/ui/editors/autonumeric.ts:1383](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1383)

Setting keys that can be passed through from editor options.

***

### defaults

> `static` **defaults**: [`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

Defined in: [src/ui/editors/autonumeric.ts:1022](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1022)

Default autoNumeric options.

## Methods

### clear()

> `static` **clear**(`input`): `void`

Defined in: [src/ui/editors/autonumeric.ts:1304](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1304)

Clears an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

`void`

***

### destroy()

> `static` **destroy**(`input`): `void`

Defined in: [src/ui/editors/autonumeric.ts:1228](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1228)

Removes autoNumeric settings and event handlers from an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

`void`

***

### getSettings()

> `static` **getSettings**(`input`): [`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

Defined in: [src/ui/editors/autonumeric.ts:1369](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1369)

Returns the autoNumeric settings for an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

[`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

The settings.

***

### getValue()

> `static` **getValue**(`input`): `string`

Defined in: [src/ui/editors/autonumeric.ts:1329](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1329)

Returns the unformatted numeric value of an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

`string`

The numeric value as a string.

***

### hasInstance()

> `static` **hasInstance**(`input`): `boolean`

Defined in: [src/ui/editors/autonumeric.ts:1378](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1378)

Whether an input has an autoNumeric instance.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

`boolean`

True when initialized.

***

### init()

> `static` **init**(`input`, `options`): `void`

Defined in: [src/ui/editors/autonumeric.ts:1046](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1046)

Initializes autoNumeric on an input element.

#### Parameters

##### input

`HTMLInputElement`

The input element.

##### options

[`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

AutoNumeric options.

#### Returns

`void`

***

### isInRange()

> `static` **isInRange**(`input`): `boolean`

Defined in: [src/ui/editors/autonumeric.ts:1314](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1314)

Whether the number in an input is between the minimum and maximum of its settings. An empty one is, and also a number that
is set by [setValue](#setvalue) until it is changed, so that a record can be saved whose value the user didn't touch.

#### Parameters

##### input

`HTMLInputElement`

The input element.

#### Returns

`boolean`

***

### setValue()

> `static` **setValue**(`input`, `valueIn`): `string`

Defined in: [src/ui/editors/autonumeric.ts:1262](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1262)

Sets the formatted value of an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

##### valueIn

The value to set.

`string` | `number`

#### Returns

`string`

The formatted value.

***

### updateOptions()

> `static` **updateOptions**(`input`, `options`): `void`

Defined in: [src/ui/editors/autonumeric.ts:1238](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1238)

Updates autoNumeric settings on an input.

#### Parameters

##### input

`HTMLInputElement`

The input element.

##### options

[`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

The options to update.

#### Returns

`void`
