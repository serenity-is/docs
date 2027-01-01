[@serenity-is/corelib](../README.md) / Validator

# Class: Validator

Defined in: [src/base/validator.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/validator.tsx)

Form validation engine inspired by jQuery Validation and ASP.NET client validation.
Manages rules, messages, error display, and async pending state for a single form.

## Constructors

### Constructor

> **new Validator**(`form`, `options`): `Validator`

Creates a validator for a form and wires up submit / focus / key handlers.

#### Parameters

##### form

`HTMLFormElement`

Form element to validate.

##### options

[`ValidatorOptions`](../interfaces/ValidatorOptions.md)

Validator options merged over [Validator.defaults](#defaults).

#### Returns

`Validator`

## Properties

### dependTypes

> **dependTypes**: `object`

Handlers for depend-type checks used by [Validator.depend](#depend).

#### Type Declaration

##### boolean()

(`param`): `any`

###### Parameters

###### param

`any`

###### Returns

`any`

##### function()

(`param`, `element`): `any`

###### Parameters

###### param

`any`

###### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

###### Returns

`any`

##### string()

(`param`, `element`): `boolean`

###### Parameters

###### param

`any`

###### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

###### Returns

`boolean`

***

### lastActive

> **lastActive**: [`ValidatableElement`](../interfaces/ValidatableElement.md)

Last element that received focus, used by [Validator.focusInvalid](#focusinvalid).

***

### settings

> `readonly` **settings**: [`ValidatorOptions`](../interfaces/ValidatorOptions.md)

Effective settings for this validator instance (merged defaults + constructor options).

***

### autoCreateRanges

> `static` **autoCreateRanges**: `boolean` = `false`

When `true` automatically combines `min`+`max` into `range` and `minlength`+`maxlength` into `rangelength` during rule normalization.

***

### classRuleSettings

> `static` **classRuleSettings**: `Record`\<`string`, [`ValidationRules`](../type-aliases/ValidationRules.md)\>

CSS-class to rule mapping (e.g. `"required"` → `{ required: true }`).

***

### defaults

> `static` **defaults**: [`ValidatorOptions`](../interfaces/ValidatorOptions.md)

Default options applied to every new validator instance.

***

### excludedModifierKeys

> `readonly` `static` **excludedModifierKeys**: `Set`\<`string`\>

Modifier / navigation keys that should not trigger `onkeyup` re-validation.

***

### messages

> `readonly` `static` **messages**: `Record`\<`string`, `string` \| `Function`\>

Default messages keyed by validation method name. Values may be translation keys or functions.

***

### methods

> `readonly` `static` **methods**: `Record`\<`string`, [`ValidationProvider`](../type-aliases/ValidationProvider.md)\>

Built-in validation methods keyed by rule name. Extend via [Validator.addMethod](#addmethod).

## Methods

### abortRequest()

> **abortRequest**(`element`): `void`

Aborts a pending async request for an element, if any.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element whose pending request should be aborted.

#### Returns

`void`

***

### check()

> **check**(`element`): `boolean`

Runs all applicable validation rules for an element.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element to check.

#### Returns

`boolean`

`true` if valid, `false` if invalid, or `undefined` for dependency mismatch.

***

### checkForm()

> **checkForm**(): `boolean`

Validates all elements in the form without updating the display.

#### Returns

`boolean`

`true` if all elements are valid.

***

### customDataMessage()

> **customDataMessage**(`element`, `method`): `string`

Gets a custom message from HTML5 `data-msg*` attributes for an element/method.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Source element.

##### method

`string`

Validation method name.

#### Returns

`string`

The data message, if present.

***

### customMessage()

> **customMessage**(`name`, `method`): `any`

Gets a custom message from `settings.messages` for a field/method.

#### Parameters

##### name

`string`

Field name.

##### method

`string`

Validation method name.

#### Returns

`any`

The configured message, if present.

***

### defaultMessage()

> **defaultMessage**(`element`, `rule`): `any`

Resolves the default error message for a rule, checking custom messages, data attributes, and [Validator.messages](#messages).

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

##### rule

`object`

Rule descriptor with method and parameters.

###### method

`string`

###### parameters?

`any`

#### Returns

`any`

The resolved message string.

***

### defaultShowErrors()

> **defaultShowErrors**(): `void`

Default error display: highlights invalid elements, shows labels, and hides stale errors.

#### Returns

`void`

***

### depend()

> **depend**(`param`, `element`): `any`

Evaluates whether a dependency condition is met.

#### Parameters

##### param

`any`

Boolean, selector string, or function.

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Context element.

#### Returns

`any`

`true` if the dependency is satisfied.

***

### destroy()

> **destroy**(): `void`

Cleans up event handlers and removes the validator instance from the form.

#### Returns

`void`

***

### element()

> **element**(`element`): `boolean`

Validates a single element and updates error display.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element to validate.

#### Returns

`boolean`

`true` if the element is valid.

***

### elements()

> **elements**(): [`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Gets all validatable elements in the form that have rules and are not ignored.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Array of elements to validate.

***

### errors()

> **errors**(): `HTMLElement`[]

Gets existing error label elements in the form.

#### Returns

`HTMLElement`[]

Array of error label elements.

***

### errorsFor()

> **errorsFor**(`element`): `HTMLElement`[]

Gets error labels associated with an element via `for` attribute or `aria-describedby`.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

`HTMLElement`[]

Matching error label elements.

***

### findByName()

> **findByName**(`name`): [`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Finds all elements in the form with the given name.

#### Parameters

##### name

`string`

Field name to search for.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Matching elements.

***

### findDefined()

> **findDefined**(...`args`): `any`

Returns the first defined argument, allowing empty strings.

#### Parameters

##### args

...`any`[]

Values to test in order.

#### Returns

`any`

The first non-`undefined` value.

***

### findLastActive()

> **findLastActive**(): [`ValidatableElement`](../interfaces/ValidatableElement.md)

Finds the last active element among current errors, if it is still invalid.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)

The last active invalid element, or falsy if none.

***

### focusInvalid()

> **focusInvalid**(): `void`

Focuses the last active invalid element or the first invalid element.
Honors `abortHandler` and `focusInvalid` settings.

#### Returns

`void`

***

### form()

> **form**(): `boolean`

Validates the entire form, updates error state, and shows errors.

#### Returns

`boolean`

`true` if the form is valid.

***

### formatAndAdd()

> **formatAndAdd**(`element`, `rule`): `void`

Formats the error message for a failed rule and records it in the error map/list.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element that failed.

##### rule

`object`

Rule that failed.

###### method

`string`

###### parameters

`any`

#### Returns

`void`

***

### hideErrors()

> **hideErrors**(): `void`

Hides currently tracked error labels.

#### Returns

`void`

***

### hideThese()

> **hideThese**(`errors`): `void`

Hides a set of error labels.

#### Parameters

##### errors

`HTMLElement`[]

Error label elements to hide.

#### Returns

`void`

***

### idOrName()

> **idOrName**(`element`): `string`

Gets the identifier used for error label association (`name` for radio/checkbox, otherwise `id` or `name`).

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

`string`

The identifier string.

***

### invalidElements()

> **invalidElements**(): [`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Gets elements that are currently invalid.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Invalid elements.

***

### numberOfInvalids()

> **numberOfInvalids**(): `number`

Gets the count of currently invalid fields.

#### Returns

`number`

Number of invalid entries.

***

### prepareElement()

> **prepareElement**(`element`): `void`

Prepares state for validating a single element.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element to prepare for.

#### Returns

`void`

***

### prepareForm()

> **prepareForm**(): `void`

Prepares state for a full form validation pass.

#### Returns

`void`

***

### previousValue()

> **previousValue**(`element`, `method`): `any`

Gets or creates the cached previous value for a remote validation method.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

##### method

`string`

Validation method name (defaults to `"remote"`).

#### Returns

`any`

The cached previous value object.

***

### reset()

> **reset**(): `void`

Resets internal state and clears the current element list.

#### Returns

`void`

***

### resetAll()

> **resetAll**(): `void`

Resets all validation state including displayed errors.

#### Returns

`void`

***

### resetElements()

> **resetElements**(`elements`): `void`

Resets visual validation state for a set of elements.

#### Parameters

##### elements

[`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Elements to reset.

#### Returns

`void`

***

### resetForm()

> **resetForm**(): `void`

Resets form validation state, hides errors, and clears `aria-invalid` attributes.

#### Returns

`void`

***

### resetInternals()

> **resetInternals**(): `void`

Resets internal error tracking without touching the DOM.

#### Returns

`void`

***

### showErrors()

> **showErrors**(`errors?`): `void`

Displays validation errors, merging optional additional errors into the current state.

#### Parameters

##### errors?

[`ValidationErrorMap`](../interfaces/ValidationErrorMap.md)

Optional additional error map to merge before display.

#### Returns

`void`

***

### showLabel()

> **showLabel**(`element`, `message?`): `void`

Creates or updates the error label for an element.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

##### message?

`string`

Error message; when omitted shows the success state if configured.

#### Returns

`void`

***

### size()

> **size**(): `number`

Gets the number of current validation errors.

#### Returns

`number`

Error count.

***

### startRequest()

> **startRequest**(`element`): `void`

Marks an async validation request as pending for an element.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element with a pending remote check.

#### Returns

`void`

***

### stopRequest()

> **stopRequest**(`element`, `valid`): `void`

Clears a pending async request and triggers form submit / invalid-form handling as needed.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element whose request completed.

##### valid

`boolean`

Whether the async result was valid.

#### Returns

`void`

***

### valid()

> **valid**(): `boolean`

Whether there are currently no validation errors.

#### Returns

`boolean`

`true` if valid.

***

### validationTargetFor()

> **validationTargetFor**(`element`): [`ValidatableElement`](../interfaces/ValidatableElement.md)

Resolves the actual element to validate (first member of a radio/checkbox group, filtered by `ignore`).

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Source element.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)

The validation target, or `undefined` if filtered out.

***

### validElements()

> **validElements**(): [`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Gets elements among [Validator.currentElements](Validator.md) that are currently valid.

#### Returns

[`ValidatableElement`](../interfaces/ValidatableElement.md)[]

Valid elements.

***

### addClassRules()

> `static` **addClassRules**(`className`, `rules`): `void`

Adds validation rules associated with a CSS class.

#### Parameters

##### className

`string` \| `any`

Class name or map of class names to rules.

##### rules

[`ValidationRules`](../type-aliases/ValidationRules.md)

Rules to associate when `className` is a string.

#### Returns

`void`

***

### addCustomRule()

> `static` **addCustomRule**(`element`, `rule`, `uniqueName?`): `void`

Adds a custom validation callback for an element. Multiple callbacks can be registered under distinct `uniqueName` keys.

#### Parameters

##### element

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection (first element is used).

##### rule

(`input`) => `string`

Callback returning an error message string when invalid, or `null`/`undefined` when valid.

##### uniqueName?

`string`

Optional key to allow independent removal; defaults to `""`.

#### Returns

`void`

***

### addMethod()

> `static` **addMethod**(`name`, `method`, `message?`): `void`

Registers a new validation method.

#### Parameters

##### name

`string`

Method / rule name.

##### method

[`ValidationProvider`](../type-aliases/ValidationProvider.md)

Validation function.

##### message?

`string`

Optional default error message for the method.

#### Returns

`void`

***

### attributeRules()

> `static` **attributeRules**(`element`): [`ValidationRules`](../type-aliases/ValidationRules.md)

Gets rules derived from HTML attributes (e.g. `required`, `minlength`, `type`).

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

[`ValidationRules`](../type-aliases/ValidationRules.md)

Attribute-derived rules.

***

### classRules()

> `static` **classRules**(`element`): [`ValidationRules`](../type-aliases/ValidationRules.md)

Gets rules derived from the element's CSS classes.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

[`ValidationRules`](../type-aliases/ValidationRules.md)

Rules inferred from classes.

***

### compareBound()

> `static` **compareBound**(`value`, `param`): `number`

Compares a form value against a min/max/range bound. When the bound is a `bigint`
(used for 64-bit integer bounds beyond the safe integer range), the value is compared
exactly as a bigint instead of losing precision through `Number` coercion.

#### Parameters

##### value

`any`

The value to compare.

##### param

`any`

The bound (number, string or bigint).

#### Returns

`number`

Negative if value &lt; bound, positive if value &gt; bound, `0` if equal, or `NaN` when not comparable.

***

### dataRules()

> `static` **dataRules**(`element`): `any`

Gets rules derived from `data-rule-*` attributes.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

`any`

Data-attribute rules.

***

### elementValue()

> `static` **elementValue**(`element`): `any`

Extracts the current value from a form element, normalizing special cases
(radio / checkbox groups, number inputs, file inputs, contenteditable).

#### Parameters

##### element

`HTMLElement`

Source element.

#### Returns

`any`

The extracted value (`string`, `number`, `string[]`, or `null`).

***

### getHighlightTarget()

> `static` **getHighlightTarget**(`el`): `HTMLElement`

Gets the element that should be highlighted for validation feedback.
Checks `data-vx-highlight`, hidden `textarea` editors, and `select2-offscreen`.

#### Parameters

##### el

`HTMLElement`

Source form element.

#### Returns

`HTMLElement`

The highlight target element, or `undefined` if none.

***

### getInstance()

> `static` **getInstance**(`element`): `Validator`

Gets the validator instance associated with a form or an element inside a form.

#### Parameters

##### element

`HTMLFormElement` \| `Node` \| `ArrayLike`\<`HTMLElement`\>

Form element, form-associated element, or array-like collection.

#### Returns

`Validator`

The validator instance, or `null` if not found.

***

### getLength()

> `static` **getLength**(`value`, `element`): `number`

Gets the logical length of a value for `minlength` / `maxlength` checks.
Handles selects, checkbox groups, and plain strings.

#### Parameters

##### value

[`ValidationValue`](../type-aliases/ValidationValue.md)

Raw field value.

##### element

`HTMLElement`

Source element (used for select / checkbox groups).

#### Returns

`number`

Length of the value.

***

### isCheckOrRadio()

> `static` **isCheckOrRadio**(`element`): `element` is `HTMLInputElement`

Whether the element is a checkbox or radio input.

#### Parameters

##### element

`Node`

Element to test.

#### Returns

`element` is `HTMLInputElement`

`true` if checkbox or radio.

***

### isContentEditable()

> `static` **isContentEditable**(`element`): `boolean`

Whether the element is content-editable.

#### Parameters

##### element

`HTMLElement`

Element to test.

#### Returns

`boolean`

`true` if `contenteditable` is set and not `"false"`.

***

### isValidatableElement()

> `static` **isValidatableElement**(`element`): `element` is [`ValidatableElement`](../interfaces/ValidatableElement.md)

Checks if `element` is validatable (`input`, `select`, `textarea`).

#### Parameters

##### element

`EventTarget`

The element to check.

#### Returns

`element` is [`ValidatableElement`](../interfaces/ValidatableElement.md)

`true` if validatable, otherwise `false`.

***

### normalizeAttributeRule()

> `static` **normalizeAttributeRule**(`rules`, `type`, `method`, `value`): `void`

Normalizes a single attribute rule value (e.g. coercing `min`/`max`/`step` to numbers).

#### Parameters

##### rules

[`ValidationRules`](../type-aliases/ValidationRules.md)

Rules object to mutate.

##### type

`string`

Element `type` attribute.

##### method

`string`

Rule method name.

##### value

[`ValidationValue`](../type-aliases/ValidationValue.md) \| `bigint`

Raw attribute value.

#### Returns

`void`

***

### normalizeRules()

> `static` **normalizeRules**(`rules`, `element`): [`ValidationRules`](../type-aliases/ValidationRules.md)

Normalizes a merged rules object: handles `depends`, coerces numeric params, and optionally auto-creates ranges.

#### Parameters

##### rules

[`ValidationRules`](../type-aliases/ValidationRules.md)

Raw merged rules.

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

[`ValidationRules`](../type-aliases/ValidationRules.md)

Normalized rules.

***

### optional()

> `static` **optional**(`element`, `value?`): `""` \| `"dependency-mismatch"`

Checks whether a field is optional (not required and empty).

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Element to test.

##### value?

[`ValidationValue`](../type-aliases/ValidationValue.md)

Optional explicit value; when omitted the element's current value is used.

#### Returns

`""` \| `"dependency-mismatch"`

Truthy optional marker or falsy when required / non-empty; `"dependency-mismatch"` when the required rule is absent and value is empty.

***

### removeCustomRule()

> `static` **removeCustomRule**(`element`, `uniqueName`): `void`

Removes a custom validation callback previously added with [Validator.addCustomRule](#addcustomrule).

#### Parameters

##### element

`HTMLElement` \| `ArrayLike`\<`HTMLElement`\>

Target element or array-like collection.

##### uniqueName

`string`

Key under which the rule was registered.

#### Returns

`void`

***

### rules()

> `static` **rules**(`element`, `command?`, `argument?`): [`ValidationRules`](../type-aliases/ValidationRules.md)

Gets or mutates the validation rules for an element.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

##### command?

`"add"` \| `"remove"`

`"add"` to add rules, `"remove"` to remove rules, or omitted to read.

##### argument?

`any`

Rules to add or space-separated method names to remove.

#### Returns

[`ValidationRules`](../type-aliases/ValidationRules.md)

The aggregated rules (or removed rules when `command` is `"remove"`).

***

### staticRules()

> `static` **staticRules**(`element`): [`ValidationRules`](../type-aliases/ValidationRules.md)

Gets rules from the validator's static `settings.rules` for the element's name.

#### Parameters

##### element

[`ValidatableElement`](../interfaces/ValidatableElement.md)

Target element.

#### Returns

[`ValidationRules`](../type-aliases/ValidationRules.md)

Static rules object.

***

### valid()

> `static` **valid**(`element`): `boolean`

Validates a form or a single element using its associated validator.

#### Parameters

##### element

`HTMLFormElement` \| [`ValidatableElement`](../interfaces/ValidatableElement.md) \| `ArrayLike`\<[`ValidatableElement`](../interfaces/ValidatableElement.md)\>

Form or field element (or array-like collection; first element is used).

#### Returns

`boolean`

`true` if valid, `false` otherwise (or `false` if no validator is found).
