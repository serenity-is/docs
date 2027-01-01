[@serenity-is/corelib](../README.md) / UrlValidationRule

# Class: UrlValidationRule

Defined in: [src/ui/helpers/builtinvalidationrules.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/helpers/builtinvalidationrules.ts)

Requires an address, as the url class of the validator does.

## Extends

- [`ValidationRule`](ValidationRule.md)

## Properties

### defaultText

> **defaultText**: `string` = `"Please enter a valid URL (e.g. https://www.example.com)."`

The text of the message for when its key has no text, e.g. the English one.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`defaultText`](ValidationRule.md#defaulttext)

***

### textKey

> **textKey**: `string` = `"Validation.Url"`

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

> **check**(`value`, `_`, `context`): `boolean`

Checks a value by the rule. It is not called for an empty value, i.e. null, an empty string or an empty list, as
being required is a rule of its own.

#### Parameters

##### value

`any`

The value, e.g. a number for a decimal editor, or a text.

##### \_

`any`

##### context

[`ValidationRuleContext`](../interfaces/ValidationRuleContext.md)

The element and the other fields.

#### Returns

`boolean`

Whether the value is valid.

#### Overrides

[`ValidationRule`](ValidationRule.md).[`check`](ValidationRule.md#check)

## Inherited Members

From [`ValidationRule`](ValidationRule.md): [`getDefaultText`](ValidationRule.md#getdefaulttext), [`getMessageArgs`](ValidationRule.md#getmessageargs), [`getTextKey`](ValidationRule.md#gettextkey), [`registerRule`](ValidationRule.md#registerrule)
