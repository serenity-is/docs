[@serenity-is/corelib](../README.md) / InitGlobalMappingsOptions

# Interface: InitGlobalMappingsOptions

Defined in: [src/compat/init-global-mappings.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/compat/init-global-mappings.ts)

Options bag for [initGlobalMappings](../functions/initGlobalMappings.md).

## Properties

### bootstrap?

> `optional` **bootstrap**: `any`

Bootstrap module (unwraps `.default` if needed) to expose as `bootstrap`.

***

### corelib?

> `optional` **corelib**: `any`

Core library exports to expose as `Serenity` / `Q` globals.

***

### domwise?

> `optional` **domwise**: `any`

`domwise` package exports to merge into `Serenity`.

***

### extensions?

> `optional` **extensions**: `any`

`extensions` package exports to merge into `Serenity` / `Serenity.Extensions`.

***

### flatpickr?

> `optional` **flatpickr**: `any`

flatpickr module to expose as `flatpickr` (also calls [initFlatpickrLocale](../functions/initFlatpickrLocale.md)).

***

### glightbox?

> `optional` **glightbox**: `any`

GLightbox module to expose as `GLightbox`.

***

### globals?

> `optional` **globals**: `any`

Global object to install mappings on; defaults to [getGlobalObject](../functions/getGlobalObject.md).

***

### mousetrap?

> `optional` **mousetrap**: `any`

Mousetrap module to expose as `Mousetrap`.

***

### nprogress?

> `optional` **nprogress**: `any`

NProgress module to expose as `NProgress` (also calls [initNProgress](../functions/initNProgress.md)).

***

### proextensions?

> `optional` **proextensions**: `any`

`proextensions` package exports to merge into `Serenity`.

***

### sleekgrid?

> `optional` **sleekgrid**: `any`

`sleekgrid` package exports to expose as `Slick` and merge into `Serenity`.

***

### sortable?

> `optional` **sortable**: `any`

SortableJS module to expose as `Sortable`.
