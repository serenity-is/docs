[@serenity-is/corelib](../README.md) / LengthValidationRule

# Class: LengthValidationRule

Defined in: [src/ui/helpers/builtinvalidationrules.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/builtinvalidationrules.ts)

Requires the length of a text, or of a list, to be between a minimum and a maximum, the parameters being `[min, max]`.

## Extends

- [`ValidationRule`](ValidationRule.md)

## Properties

### defaultText

> **defaultText**: `string` = `"Please enter no more than {0} characters."`

The text of the message for when its key has no text, e.g. the English one.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`defaultText`](ValidationRule.md#defaulttext)

***

### textKey

> **textKey**: `string` = `"Validation.MaxLength"`

The local text key of the message of the rule, which can have the parameters of the rule as `{0}`, `{1}`, used when
the attribute gives no message of its own.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`textKey`](ValidationRule.md#textkey)

***

### \[Symbol.typeInfo\]

> `static` **\[Symbol.typeInfo\]**: [`ClassTypeInfo`](../type-aliases/ClassTypeInfo.md)\<`"Serenity."`\>

#### Overrides

[`ValidationRule`](ValidationRule.md).[`[Symbol.typeInfo]`](ValidationRule.md#symboltypeinfo)

## Methods

### check()

> **check**(`value`, `params`): `boolean`

Checks a value by the rule. It is not called for an empty value, i.e. null, an empty string or an empty list, as
being required is a rule of its own.

#### Parameters

##### value

`any`

The value, e.g. a number for a decimal editor, or a text.

##### params

\[`number`, `number` \| `null`\]

The parameters of the rule, as the server sends them.

#### Returns

`boolean`

Whether the value is valid.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`check`](ValidationRule.md#check)

***

### getDefaultText()

> **getDefaultText**(`params`): `string`

Gets the text of the message for when its key has no text, by default [defaultText](#defaulttext).

#### Parameters

##### params

\[`number`, `number` \| `null`\]

The parameters of the rule.

#### Returns

`string`

#### Overrides

[`ValidationRule`](ValidationRule.md).[`getDefaultText`](ValidationRule.md#getdefaulttext)

***

### getMessageArgs()

> **getMessageArgs**(`params`): `any`[]

Gets what the message has as `{0}`, `{1}` and so on, by default the parameters of the rule.

#### Parameters

##### params

\[`number`, `number` \| `null`\]

The parameters of the rule.

#### Returns

`any`[]

#### Overrides

[`ValidationRule`](ValidationRule.md).[`getMessageArgs`](ValidationRule.md#getmessageargs)

***

### getTextKey()

> **getTextKey**(`params`): `string`

Gets the local text key of the message, by default [textKey](#textkey), which a rule can choose by its parameters, e.g.
a length rule by whether it has a minimum.

#### Parameters

##### params

\[`number`, `number` \| `null`\]

The parameters of the rule.

#### Returns

`string`

#### Overrides

[`ValidationRule`](ValidationRule.md).[`getTextKey`](ValidationRule.md#gettextkey)

## Inherited Members

From [`ValidationRule`](ValidationRule.md): [`registerRule`](ValidationRule.md#registerrule)
