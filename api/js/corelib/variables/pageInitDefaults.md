[@serenity-is/corelib](../README.md) / pageInitDefaults

# Variable: pageInitDefaults

> `const` **pageInitDefaults**: `object`

Defined in: [src/compat/layout.ts:11](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/layout.ts#L11)

Defaults of [gridPageInit](../functions/gridPageInit.md) and [panelPageInit](../functions/panelPageInit.md).

## Type Declaration

### pageHeader

> **pageHeader**: `boolean`

Whether a grid that gridPageInit or panelPageInit creates puts its title, and the toolbar buttons with the
actions in pageHeaderActions, in the header of its page, the `section.content-header` of the `section.content`
that contains it, which is created when the layout has none, see [pageHeaderPlacement](../functions/pageHeaderPlacement.md). It is skipped
when that header already has an `h1`, when the props set titleElement or buttonElement, and for a widget that
is passed already created. Other widgets ignore these options. Default is null, which is false.

### pageHeaderActions

> **pageHeaderActions**: `string`[]

The actions of the toolbar buttons that go into the header of the page. Default is null, which is `["add"]`.
