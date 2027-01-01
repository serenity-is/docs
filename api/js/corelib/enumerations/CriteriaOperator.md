[@serenity-is/corelib](../README.md) / CriteriaOperator

# Enumeration: CriteriaOperator

Defined in: [src/base/criteria.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/criteria.ts)

String constants for every operator that can appear in a Serenity criteria expression.

## Remarks

Values match the wire-format tokens accepted by the server (e.g. `"="`, `"like"`,
`"is null"`). Exposed also as [Criteria.Operator](../@serenity-is/namespaces/Criteria/variables/Operator.md) for convenience.

## Enumeration Members

### and

> **and**: `"and"`

Logical AND (`and`).

***

### eq

> **eq**: `"="`

Equality (`=`).

***

### exists

> **exists**: `"exists"`

EXISTS (`exists`).

***

### ge

> **ge**: `">="`

Greater than or equal (`>=`).

***

### gt

> **gt**: `">"`

Greater than (`>`).

***

### in

> **in**: `"in"`

IN (`in`).

***

### isNotNull

> **isNotNull**: `"is not null"`

IS NOT NULL (`is not null`).

***

### isNull

> **isNull**: `"is null"`

IS NULL (`is null`).

***

### le

> **le**: `"<="`

Less than or equal (`<=`).

***

### like

> **like**: `"like"`

LIKE (`like`).

***

### lt

> **lt**: `"<"`

Less than (`<`).

***

### ne

> **ne**: `"!="`

Not equal (`!=`).

***

### not

> **not**: `"not"`

Logical NOT (`not`).

***

### notIn

> **notIn**: `"not in"`

NOT IN (`not in`).

***

### notLike

> **notLike**: `"not like"`

NOT LIKE (`not like`).

***

### or

> **or**: `"or"`

Logical OR (`or`).

***

### paren

> **paren**: `"()"`

Parentheses grouping `()` .

***

### xor

> **xor**: `"xor"`

Logical XOR (`xor`).
