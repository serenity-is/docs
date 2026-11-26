[@serenity-is/corelib](../README.md) / TypeInfo

# Type Alias: TypeInfo\<TypeName\>

> **TypeInfo**\<`TypeName`\> = `object`

Defined in: [src/base/system-internal.ts:29](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L29)

Type information for a registered type.

## Type Parameters

### TypeName

`TypeName`

## Properties

### customAttributes?

> `optional` **customAttributes**: [`CustomAttribute`](../classes/CustomAttribute.md)[]

Defined in: [src/base/system-internal.ts:37](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L37)

Custom attributes

***

### enumFlags?

> `optional` **enumFlags**: `boolean`

Defined in: [src/base/system-internal.ts:39](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L39)

Enum flags

***

### enumIcons?

> `optional` **enumIcons**: `Record`\<`string` \| `number`, `string`\>

Defined in: [src/base/system-internal.ts:43](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L43)

Icon classes mapping enum values (numeric or string) to icon class names

***

### enumKind?

> `optional` **enumKind**: `"numeric"` \| `"string"`

Defined in: [src/base/system-internal.ts:41](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L41)

Whether the enum has string members (a StringEnum), which is determined when it is registered

***

### enumTextKeys?

> `optional` **enumTextKeys**: `Record`\<`string` \| `number`, `string`\>

Defined in: [src/base/system-internal.ts:48](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L48)

Local text keys of the enum members that do not use the one their enum implies, e.g.
`{ '2': 'My.Read.Key' }`, of which an empty string means the member has no key, and its text is shown as it is.

***

### enumTexts?

> `optional` **enumTexts**: `Record`\<`string` \| `number`, `string`\>

Defined in: [src/base/system-internal.ts:50](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L50)

Texts of the enum members that are shown as they are, i.e. the ones that have no local text key

***

### interfaces?

> `optional` **interfaces**: `any`[]

Defined in: [src/base/system-internal.ts:35](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L35)

Implemented interfaces

***

### registered?

> `optional` **registered**: `boolean`

Defined in: [src/base/system-internal.ts:52](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L52)

Registered flag

***

### typeKind

> **typeKind**: `"class"` \| `"enum"` \| `"interface"`

Defined in: [src/base/system-internal.ts:31](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L31)

Type kind, can be "class", "enum", "interface"

***

### typeName

> **typeName**: [`StringLiteral`](StringLiteral.md)\<`TypeName`\> \| `string` & `object`

Defined in: [src/base/system-internal.ts:33](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts#L33)

Registered type name
