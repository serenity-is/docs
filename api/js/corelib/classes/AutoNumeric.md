[@serenity-is/corelib](../README.md) / AutoNumeric

# Class: AutoNumeric

Defined in: [src/ui/editors/autonumeric.ts:1015](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1015)

A jQuery-independent port of the autoNumeric library for formatting numeric inputs.

## Constructors

### Constructor

> **new AutoNumeric**(): `AutoNumeric`

#### Returns

`AutoNumeric`

## Properties

### allowedSettingKeys

> `readonly` `static` **allowedSettingKeys**: `Set`\<`string`\>

Defined in: [src/ui/editors/autonumeric.ts:1379](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1379)

Setting keys that can be passed through from editor options.

***

### defaults

> `static` **defaults**: [`AutoNumericOptions`](../interfaces/AutoNumericOptions.md)

Defined in: [src/ui/editors/autonumeric.ts:1018](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1018)

Default autoNumeric options.

## Methods

### clear()

> `static` **clear**(`input`): `void`

Defined in: [src/ui/editors/autonumeric.ts:1300](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1300)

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

Defined in: [src/ui/editors/autonumeric.ts:1224](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1224)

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

Defined in: [src/ui/editors/autonumeric.ts:1365](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1365)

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

Defined in: [src/ui/editors/autonumeric.ts:1325](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1325)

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

Defined in: [src/ui/editors/autonumeric.ts:1374](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1374)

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

Defined in: [src/ui/editors/autonumeric.ts:1042](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1042)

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

Defined in: [src/ui/editors/autonumeric.ts:1310](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1310)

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

Defined in: [src/ui/editors/autonumeric.ts:1258](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1258)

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

Defined in: [src/ui/editors/autonumeric.ts:1234](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/autonumeric.ts#L1234)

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
