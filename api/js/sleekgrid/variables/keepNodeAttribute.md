[@serenity-is/sleekgrid](../README.md) / keepNodeAttribute

# Variable: keepNodeAttribute

> `const` **keepNodeAttribute**: `"data-slick-keep"` = `"data-slick-keep"`

Defined in: [src/grid/internal.tsx:74](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/grid/internal.tsx#L74)

Attribute of an element that a formatter keeps and returns again for later drawings of its cell. The grid takes such
an element out of a cell before it cleans up the contents of the cell, so its owner has to dispose it.
