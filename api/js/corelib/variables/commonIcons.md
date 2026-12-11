[@serenity-is/corelib](../README.md) / commonIcons

# Variable: commonIcons

> `const` **commonIcons**: [`CommonIcons`](../interfaces/CommonIcons.md)

Defined in: [src/base/icons.ts:364](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L364)

The CSS classes of the icons the framework uses for the purposes shared between its widgets and pages. They are
read when something renders, so an application can replace an icon everywhere at once in its script
initialization, e.g. to use another icon set:
```ts
commonIcons.refresh = "sv-refresh";
commonIcons.delete = faIcon("trash-o", "danger");
```
The values have no color. A widget that colors an icon, e.g. the buttons of the grids and dialogs, adds its color
with [iconWithColor](../functions/iconWithColor.md), unless the value here has a color class (`text-*`) of its own, which is used then.
A grid or dialog can still set the `icon` of one of its buttons itself.
