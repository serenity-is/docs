[@serenity-is/corelib](../README.md) / CheckLabelPosition

# Enumeration: CheckLabelPosition

Defined in: [src/ui/editors/booleaneditor.tsx](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/ui/editors/booleaneditor.tsx)

Where the caption of a checkbox is, when it is rendered in a form field.

## Enumeration Members

### End

> **End**: `1`

The checkbox is first and the caption is after it, on the end side (right in LTR). It saves horizontal space, and lets several checkboxes share a row.

***

### EndAligned

> **EndAligned**: `2`

Like `End`, but the caption area before the checkbox is left empty, so the checkbox starts where the other editors do. For a checkbox alone in its row.

***

### Start

> **Start**: `0`

The default: the caption is at the start (left in LTR) in the caption area, and the checkbox is after it, where the other editors start.
