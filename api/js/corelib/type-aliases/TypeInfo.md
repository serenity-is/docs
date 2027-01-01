[@serenity-is/corelib](../README.md) / TypeInfo

# Type Alias: TypeInfo\<TypeName\>

> **TypeInfo**\<`TypeName`\> = `object`

Defined in: [src/base/system-internal.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/system-internal.ts)

Type information for a registered type.

## Type Parameters

### TypeName

`TypeName`

## Properties

### customAttributes?

> `optional` **customAttributes**: [`CustomAttribute`](../classes/CustomAttribute.md)[]

Custom attributes

***

### enumFlags?

> `optional` **enumFlags**: `boolean`

Enum flags

***

### enumIcons?

> `optional` **enumIcons**: `Record`\<`string` \| `number`, `string`\>

Icon classes mapping enum values (numeric or string) to icon class names

***

### enumKind?

> `optional` **enumKind**: `"numeric"` \| `"string"`

Whether the enum has string members (a StringEnum), which is determined when it is registered

***

### enumTextKeys?

> `optional` **enumTextKeys**: `Record`\<`string` \| `number`, `string`\>

Local text keys of the enum members that do not use the one their enum implies, e.g.
`{ '2': 'My.Read.Key' }`, of which an empty string means the member has no key, and its text is shown as it is.

***

### enumTexts?

> `optional` **enumTexts**: `Record`\<`string` \| `number`, `string`\>

Texts of the enum members that are shown as they are, i.e. the ones that have no local text key

***

### interfaces?

> `optional` **interfaces**: `any`[]

Implemented interfaces

***

### registered?

> `optional` **registered**: `boolean`

Registered flag

***

### typeKind

> **typeKind**: `"class"` \| `"enum"` \| `"interface"`

Type kind, can be "class", "enum", "interface"

***

### typeName

> **typeName**: [`StringLiteral`](StringLiteral.md)\<`TypeName`\> \| `string` & `object`

Registered type name
