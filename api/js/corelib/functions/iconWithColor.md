[@serenity-is/corelib](../README.md) / iconWithColor

# Function: iconWithColor()

> **iconWithColor**(`icon`, `color`): `string`

Defined in: [src/base/icons.ts:410](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/icons.ts#L410)

Adds a text color to an icon, unless the icon has a text color class (`text-*`) of its own. It is how the widgets
color the icons of [commonIcons](../variables/commonIcons.md), so that an icon set there with a color keeps it.

## Parameters

### icon

`string`

The classes of the icon, e.g. `commonIcons.add`.

### color

[`TextColor`](../type-aliases/TextColor.md)

The color to add.

## Returns

`string`

The classes with the color, e.g. `"fa fa-plus text-green"`.
