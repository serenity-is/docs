[@serenity-is/corelib](../README.md) / CompareValidationRule

# Class: CompareValidationRule

Defined in: [src/ui/helpers/builtinvalidationrules.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/builtinvalidationrules.ts)

Requires the same value as another field, the name of which is the parameter, an empty one being the same as another.

## Extends

- [`ValidationRule`](ValidationRule.md)

## Properties

### defaultText

> **defaultText**: `string` = `"Please enter the same value again."`

The text of the message for when its key has no text, e.g. the English one.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`defaultText`](ValidationRule.md#defaulttext)

***

### textKey

> **textKey**: `string` = `"Validation.Compare"`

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

> **check**(`value`, `params`, `context`): `boolean`

Checks a value by the rule. It is not called for an empty value, i.e. null, an empty string or an empty list, as
being required is a rule of its own.

#### Parameters

##### value

`any`

The value, e.g. a number for a decimal editor, or a text.

##### params

`string`

The parameters of the rule, as the server sends them.

##### context

[`ValidationRuleContext`](../interfaces/ValidationRuleContext.md)

The element and the other fields.

#### Returns

`boolean`

Whether the value is valid.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`check`](ValidationRule.md#check)

***

### getMessageArgs()

> **getMessageArgs**(): `any`[]

Gets what the message has as `{0}`, `{1}` and so on, by default the parameters of the rule.

#### Returns

`any`[]

#### Overrides

[`ValidationRule`](ValidationRule.md).[`getMessageArgs`](ValidationRule.md#getmessageargs)

## Inherited Members

From [`ValidationRule`](ValidationRule.md): [`getDefaultText`](ValidationRule.md#getdefaulttext), [`getTextKey`](ValidationRule.md#gettextkey), [`registerRule`](ValidationRule.md#registerrule)
