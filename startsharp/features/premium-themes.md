# Premium Themes

StartSharp comes with eight themes. Each has a light and a dark scheme, and users pick both from the theme menu:

| Theme | What it looks like |
| --- | --- |
| **Carbon** | Flat and neutral, black and white with the Inter font. It is the default theme. |
| **Slate**, **Studio**, **Ember**, **Tide**, **Lilac** | Variants of Carbon with other colors. |
| **Azure** | The classic StartSharp theme. Its dark scheme is the former Cosmos theme. |
| **Glassy** | Translucent panels, like frosted glass, over a photo. |

You can try them in our demo at https://demo.serenity.is.

<video alt="Opening an order and switching themes" controls preload="metadata" poster="img/premium-themes-orders-poster.webp" data-scene="img/premium-themes-orders.scene.json">
  <source src="img/premium-themes-orders.mp4" type="video/mp4" />
</video>

<video alt="The Carbon theme in its light scheme, with the theme menu open" controls preload="metadata" poster="img/premium-themes-menu-poster.webp" data-scene="img/premium-themes-menu.scene.json">
  <source src="img/premium-themes-menu.mp4" type="video/mp4" />
</video>

<video alt="The Carbon theme in its dark scheme" controls preload="metadata" poster="img/premium-themes-dark-poster.webp" data-scene="img/premium-themes-dark.scene.json">
  <source src="img/premium-themes-dark.mp4" type="video/mp4" />
</video>

<video alt="The Orders grid in the Slate, Studio, Ember, Tide and Lilac themes, dark" controls preload="metadata" poster="img/premium-themes-variants-poster.webp" data-scene="img/premium-themes-variants.scene.json">
  <source src="img/premium-themes-variants.mp4" type="video/mp4" />
</video>

<video alt="The Glassy theme, with frosted panels over a photo" controls preload="metadata" poster="img/premium-themes-glassy-poster.webp" data-scene="img/premium-themes-glassy.scene.json">
  <source src="img/premium-themes-glassy.mp4" type="video/mp4" />
</video>

Besides *light* and *dark*, the menu has a *system* scheme, which follows the operating system.

## Settings

The themes are configured in the `Theme` section of `appsettings.json`. All settings are optional:

```json
{
  "Theme": {
    "DefaultTheme": "slate",
    "DefaultScheme": "auto",
    "ExcludedThemes": [ "glassy" ]
  }
}
```

| Setting | What it is |
| --- | --- |
| `DefaultTheme` | The theme of the users who did not choose one, `carbon` by default. |
| `DefaultScheme` | `light` (default), `dark`, or `auto` to follow the operating system. |
| `ExcludedThemes` | The built-in themes to remove from the menu. |
| `Themes` | Your own themes, see below. A theme with the same `Id` as a built-in one replaces it. |

The same options can be set in code with `services.Configure<ThemeOptions>(...)`.

## Changing a Theme

The colors, fonts, sizes and spacing of the themes are CSS variables (*tokens*), the ones of the application with the `--s-`
prefix and the ones of Bootstrap with `--bs-`. To adjust a theme, set them in your site CSS, which is loaded after the theme:

```css
:root.theme-carbon {
    --bs-primary: #7c3aed;
    --bs-primary-rgb: 124, 58, 237;
}

:root.theme-carbon[data-bs-theme=dark] {
    --bs-primary: #a78bfa;
    --bs-primary-rgb: 167, 139, 250;
}
```

The variants of Carbon have the `theme-carbon` class too, so these rules can also change them. Set the tokens of a variant with
its own class, e.g. `:root.theme-slate`. See [Design Tokens](../../framework/theming.md#design-tokens) for where the tokens
are described.

## Creating a New Theme

The easiest way is a variant of an existing theme. List it in the settings, with the theme it is based on:

```json
{
  "Theme": {
    "DefaultTheme": "corporate",
    "Themes": [
      {
        "Id": "corporate",
        "Title": "Corporate",
        "BaseTheme": "carbon",
        "SupportsLight": true,
        "SupportsDark": true
      }
    ]
  }
}
```

Then set the tokens that are different in your site CSS, for each scheme:

```css
:root.theme-corporate {
    --bs-primary: #aa2519;
    --bs-primary-rgb: 170, 37, 25;
    --bs-link-color: #aa2519;
    --bs-link-color-rgb: 170, 37, 25;
    --s-btn-primary-bg: #aa2519;
    --s-btn-primary-color: #fff;
    --s-btn-primary-hover-bg: #93200f;
    --s-btn-primary-active-bg: #7d1b0d;
    --s-sidebar-band-bg: #63032f;
    --s-sidebar-band-link: #ffc3b0;
    --s-sidebar-band-link-active: #fff;
}

:root.theme-corporate[data-bs-theme=dark] {
    --bs-primary: #f0897f;
    --bs-primary-rgb: 240, 137, 127;
    --bs-link-color: #f0897f;
    --bs-link-color-rgb: 240, 137, 127;
}
```

The first block applies to both schemes, so the second one only has the tokens that are different in the dark scheme. The
tokens that neither block sets come from Carbon.

Texts and icons on the primary color are white in the light scheme of Carbon and almost black in its dark one, as its blue is a
light one there. Set `--s-on-primary` if your primary color needs the other one, and `--s-on-status` for the ones on green and red.

| Property | What it is |
| --- | --- |
| `Id` | The `html` element gets the `theme-{Id}` class, and `data-bs-theme="light"` or `"dark"` for the scheme. |
| `Title` | The name in the menu, the `Id` by default. It is translated with the `Controls.ThemeSelection.Themes.{Title}` text. |
| `BaseTheme` | The theme this one is a variant of, whose class the page gets too. Without it, the theme has to set all the tokens itself. |
| `SupportsLight`, `SupportsDark` | The schemes it has. A theme only has the light one by default. |
| `LightClass`, `DarkClass` | Extra CSS classes for a scheme. Azure uses them to keep its former names, `theme-azure-light` and `theme-cosmos-dark`, so the CSS written for them keeps working. |

## See Also

- [Theming and CSS Customization](../../framework/theming.md)
- [Grid Appearance](../../grids/appearance.md)
