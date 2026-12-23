[@serenity-is/corelib](../README.md) / CriteriaOperator

# Enumeration: CriteriaOperator

Defined in: [src/base/criteria.ts:1010](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1010)

String constants for every operator that can appear in a Serenity criteria expression.

## Remarks

Values match the wire-format tokens accepted by the server (e.g. `"="`, `"like"`,
`"is null"`). Exposed also as [Criteria.Operator](../@serenity-is/namespaces/Criteria/variables/Operator.md) for convenience.

## Enumeration Members

### and

> **and**: `"and"`

Defined in: [src/base/criteria.ts:1022](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1022)

Logical AND (`and`).

***

### eq

> **eq**: `"="`

Defined in: [src/base/criteria.ts:1028](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1028)

Equality (`=`).

***

### exists

> **exists**: `"exists"`

Defined in: [src/base/criteria.ts:1020](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1020)

EXISTS (`exists`).

***

### ge

> **ge**: `">="`

Defined in: [src/base/criteria.ts:1034](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1034)

Greater than or equal (`>=`).

***

### gt

> **gt**: `">"`

Defined in: [src/base/criteria.ts:1032](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1032)

Greater than (`>`).

***

### in

> **in**: `"in"`

Defined in: [src/base/criteria.ts:1040](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1040)

IN (`in`).

***

### isNotNull

> **isNotNull**: `"is not null"`

Defined in: [src/base/criteria.ts:1018](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1018)

IS NOT NULL (`is not null`).

***

### isNull

> **isNull**: `"is null"`

Defined in: [src/base/criteria.ts:1016](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1016)

IS NULL (`is null`).

***

### le

> **le**: `"<="`

Defined in: [src/base/criteria.ts:1038](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1038)

Less than or equal (`<=`).

***

### like

> **like**: `"like"`

Defined in: [src/base/criteria.ts:1044](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1044)

LIKE (`like`).

***

### lt

> **lt**: `"<"`

Defined in: [src/base/criteria.ts:1036](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1036)

Less than (`<`).

***

### ne

> **ne**: `"!="`

Defined in: [src/base/criteria.ts:1030](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1030)

Not equal (`!=`).

***

### not

> **not**: `"not"`

Defined in: [src/base/criteria.ts:1014](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1014)

Logical NOT (`not`).

***

### notIn

> **notIn**: `"not in"`

Defined in: [src/base/criteria.ts:1042](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1042)

NOT IN (`not in`).

***

### notLike

> **notLike**: `"not like"`

Defined in: [src/base/criteria.ts:1046](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1046)

NOT LIKE (`not like`).

***

### or

> **or**: `"or"`

Defined in: [src/base/criteria.ts:1024](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1024)

Logical OR (`or`).

***

### paren

> **paren**: `"()"`

Defined in: [src/base/criteria.ts:1012](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1012)

Parentheses grouping `()` .

***

### xor

> **xor**: `"xor"`

Defined in: [src/base/criteria.ts:1026](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts#L1026)

Logical XOR (`xor`).
