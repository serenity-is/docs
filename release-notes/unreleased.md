# Unreleased

## Keyboard, Zoom, High Contrast and Print

Your pages work better for more people, with no change to your own code:

- A *Skip to content* link is the first thing the Tab key reaches, so keyboard users don't pass the whole menu on each page.
- One focus ring for everything without one, in a token that a theme can change.
- People can zoom the pages on phones, and fields have a 16px text on touch screens, so iOS doesn't zoom by itself.
- When the system asks for less motion, all animations and transitions stop, also the ones of quick search, select2 and
  flatpickr.
- The high contrast mode of Windows shows the focus, and the selected rows, tabs and menu items.
- Printed pages and records leave out the menu, toolbars, pagers and buttons, and a dark theme prints in light colors.
- A printed grid has all the rows of its page, not only the ones on the screen, up to 1000 rows (the new `printRowLimit`
  option of SleekGrid).

See [Focus, Motion, High Contrast and Print](../framework/theming.md#focus-motion-high-contrast-and-print).

## Component Gallery (StartSharp)

Find the right component for your page, and copy its code. The new **Samples / Page Elements / Components** page shows the cards, key
figures, meters, small charts, avatars, badges, comments, grids and the calendar of StartSharp, each as a live example, with its code under a
code button by its title.

![The figures and charts of the components page](../startsharp/features/img/component-gallery.webp)

Press `Ctrl+K` and type `meter` or `avatar`, and go straight to the component. If you update a project, add this to `Startup.cs` after
`AddGlobalSearch` for it:

```cs
services.AddGlobalSearchProvider<Serenity.Demo.AdvancedSamples.ComponentSearchProvider>();
```

The code you see is the code that runs, so it is never out of date. Switch the theme to see how a component looks in it. Its first tab,
*Foundations*, shows the colors, tones, corners, shadows, focus ring, motion and type of the current theme as the CSS variables to use,
with the rules behind the components, e.g. one primary button in a place, and a color always with a text. The page comes with
the *Advanced Samples* of your project. See [Page Components](../startsharp/features/page-components.md).

## Callouts (StartSharp)

Tell users what they should know, right where it matters. The new `Callout` component shows a message that stays in the page, with an icon, a
title, buttons and a close button, in the alert colors of your theme:

```tsx
<Callout tone="warn" title="Background jobs are off" action={<a class="btn btn-sm btn-outline-secondary" href="/settings">Settings</a>}>
    Emails wait in the queue until you turn them on.
</Callout>
```

The messages of background jobs, the email queue, settings, users, roles, meetings and other pages now use it, so they all look the same.

## Copy Buttons (StartSharp)

Let users copy a number, a key or a link with one click. The new `CopyButton` shows a check mark when the text is copied, and tells the user if
the browser doesn't allow it:

```tsx
<CopyButton text={row.TrackingNumber} />
```

For a command in a menu, call `copyAndNotify(text, "Link copied.")`, which shows a toast. Both also work in a site without https.

## Activity Feeds (StartSharp)

Show what happened to a record as a timeline. The new `ActivityFeed` lines up entries with an icon, a picture or a dot in the color of their
tone, says who did it and when, and can put them under "Today", "Yesterday" and the dates before:

```tsx
<ActivityFeed groupByDay>
    <ActivityItem icon="fa fa-truck" tone="ok" title="Shipped" meta="Federal Shipping" time={shippedAt} timeFormat="t" />
    <ActivityItem tone="info" title="Order placed" meta="Vins et alcools Chevalier" time={orderedAt} timeFormat="t" />
</ActivityFeed>
```

The history of a record and the history of an email in the email queue use it.

## Item Lists (StartSharp)

Build the short lists of a card in a few lines. The new `ItemList` and `ItemRow` give each row a place for a picture, a title, lines under it, a
value and actions, and a row can open something and be the current one:

```tsx
<ItemList hoverActions>
    <ItemRow media={<InitialsAvatar name="Nancy Davolio" />} title="Nancy Davolio" text="Sales Representative"
        value="123 orders" actions={<button type="button" class="btn btn-sm btn-outline-secondary">Message</button>} />
</ItemList>
```

The roles and their members, the security settings of a user, and the recent and scheduled reports use it.

## Status Dots (StartSharp)

Show a status without a heavy badge. The new `StatusDot` is a small dot in the color of a tone with its text, e.g. a green *Active* in a list of
users, and can pulse for something that runs now:

```tsx
<StatusDot tone="ok">Active</StatusDot>
```

The running timer of the work log, the unread notifications and the unsaved translations use it.

## Richer Cards and Key Figures (StartSharp)

`Card` now takes a `footer`, a stripe in the color of a `tone`, a `progress` line on its bottom edge, `flush` for a list that reaches its
edges, and `href` or `onClick` to open something as a whole, while its own buttons still work. `Kpi` takes a number as its `change` and
gives it its arrow and color, also when lower is better, plus an `icon` tile and something small at its `end`, e.g. a sparkline:

```tsx
<Kpi label="Delivery time" value="8.5" unit="days" change={1.2} changeUnit=" days" lowerIsBetter />
<Kpi label="Orders" value="1,204" icon="fa fa-shopping-cart" change={8} changeUnit="%" onClick={() => openOrders()} />
```

## Empty States and Details (StartSharp)

`EmptyState` now has a `size`, a large one for a page that has nothing yet and a small one for a card, and a `tone` for *failed to load* or
*you can't see this*, with a *Retry* button from `onRetry`. With `chart` it shows over faint axes, as `MiniChart` and `BarList` now do when
they have no values. `KeyValues` takes an `icon` and a `hint` for a line, and `layout="grid"` puts each label over its value in as many
columns as fit, as the run details of the Background Jobs page do:

```tsx
<EmptyState icon="fa fa-exclamation-triangle" tone="danger" title="Couldn't load the customers" onRetry={() => load()} />
<KeyValues layout="grid" items={[["Order", "#11074"], ["Shipper", "Speedy Express"], { label: "Ship to", value: address, wide: true }]} />
```

## Run Histories (StartSharp)

See at a glance how a background job has been doing. The *Last run* column of the Background Jobs page now shows the last 20 runs of each
schedule as a row of small blocks in their colors, and a click on one opens its run. The new `StatusHistory` component draws such rows for
your own pages, e.g. the uptime of a month:

```tsx
<StatusHistory items={days.map(x => ({ tone: x.ok ? "ok" : "danger", label: x.text }))} legend={[
    { tone: "ok", text: "Operational" }, { tone: "danger", text: "Down" }]} />
```

## Times That Stay Up to Date (StartSharp)

Show when something happened the way people say it. The new `RelativeTime` component writes "5 minutes ago", "yesterday" or "in 2 hours" in the
language of the user, with the exact time as its tooltip, and changes while the page is open:

```tsx
<RelativeTime value={row.InsertDate} utc />
```

Comments, notifications, reports, background jobs, the email queue, the exception log, languages and the activity widget of dashboards now use
it, so they all follow one rule: a time that is more than a week away is shown as a date.

## Breaking Changes and Upgrading

- In an existing project, take these changes of the templates to get the skip link, zoom and dark printing; the style rules work without them:
  - In `Views/Shared/_LayoutHead.cshtml`, remove `maximum-scale=1, user-scalable=no` from the `viewport` meta tag.
  - In `Views/Shared/_Layout.cshtml`, add `@inject ITextLocalizer Localizer` at the top, put
    `<a class="s-skip-link" href="#s-main-content">@SiteLayoutTexts.SkipToContent.ToString(Localizer)</a>` before the sidebar partial, and give
    the `<section class="content">` in `<main>` the `s-skip-target` class, `id="s-main-content"` and `tabindex="-1"`.
  - Add `SkipToContent = "Skip to content"` to `texts/SiteLayoutTexts.cs`.
  - Copy `Modules/Common/script-init/layout-init.ts` and import it in `script-init/index.ts` (StartSharp), or the end of `Modules/Common/ScriptInit.ts` (Serene), which
    moves the focus for the skip link and prints a dark theme in light colors.
- If your own CSS has a rule for `prefers-reduced-motion` that only turns an animation or a transition off, you can remove it.
