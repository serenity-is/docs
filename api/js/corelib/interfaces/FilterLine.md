[@serenity-is/corelib](../README.md) / FilterLine

# Interface: FilterLine

Defined in: [src/ui/filtering/filterline.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/filtering/filterline.ts)

A single line in a filter panel, describing one filter condition.

## Properties

### criteria?

> `optional` **criteria**: `any`[]

The criteria expression for this line.

***

### displayText?

> `optional` **displayText**: `string`

Display text for this line.

***

### field?

> `optional` **field**: `string`

Field name being filtered.

***

### isOr?

> `optional` **isOr**: `boolean`

Whether this line is OR-combined with the previous line.

***

### leftParen?

> `optional` **leftParen**: `boolean`

Whether this line opens a parenthesis group.

***

### operator?

> `optional` **operator**: `string`

Operator key.

***

### rightParen?

> `optional` **rightParen**: `boolean`

Whether this line closes a parenthesis group.

***

### state?

> `optional` **state**: `any`

Persisted editor state.

***

### validationError?

> `optional` **validationError**: `string`

Validation error message, if any.
