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

![The skip link on the customers page](../framework/img/skip-link.webp)

See [Focus, Motion, High Contrast and Print](../framework/theming.md#focus-motion-high-contrast-and-print).

## Better Passwords, Sooner

Your users now see what a new password needs before they press *Save*. The change password, reset password and sign up pages, and the user
dialogs, list your password rules under the field, with a check mark for each one that is met, whether both passwords match, and how hard the
password is to guess. See [Password Strength](../framework/password-strength.md).

![The password rules on the change password page](../framework/img/password-strength.webp)

## Two-Factor Codes Without the Clicks (StartSharp)

Type the code, and you are in. The login page and the pages that set up two-factor authentication have a box for each digit, take a code that
you paste or that your phone fills in from the message, and check it once the last digit is there.

![Typing a two-factor code at sign-in](../startsharp/features/img/two-factor-code.webp)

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

![Callouts in the colors of their tones](../startsharp/features/img/component-callout.webp)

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

![The history of an order](../startsharp/features/img/component-activity-feed.webp)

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

![A team and mail folders as item lists](../startsharp/features/img/component-item-list.webp)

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

![Dots for the status of a record](../startsharp/features/img/component-status-dot.webp)

```tsx
<StatusDot tone="ok">Active</StatusDot>
```

The running timer of the work log, the unread notifications and the unsaved translations use it.

## Richer Cards and Key Figures (StartSharp)

`Card` now takes a `footer`, a stripe in the color of a `tone`, a `progress` line on its bottom edge, `flush` for a list that reaches its
edges, and `href` or `onClick` to open something as a whole, while its own buttons still work. `Kpi` takes a number as its `change` and
gives it its arrow and color, also when lower is better, plus an `icon` tile and something small at its `end`, e.g. a sparkline:

![Cards with stripes, a progress line, footers and a list](../startsharp/features/img/component-card.webp)

![Key figures with changes, icons and a sparkline](../startsharp/features/img/component-kpi.webp)

```tsx
<Kpi label="Delivery time" value="8.5" unit="days" change={1.2} changeUnit=" days" lowerIsBetter />
<Kpi label="Orders" value="1,204" icon="fa fa-shopping-cart" change={8} changeUnit="%" onClick={() => openOrders()} />
```

## Empty States and Details (StartSharp)

`EmptyState` now has a `size`, a large one for a page that has nothing yet and a small one for a card, and a `tone` for *failed to load* or
*you can't see this*, with a *Retry* button from `onRetry`. With `chart` it shows over faint axes, as `MiniChart` and `BarList` now do when
they have no values. `KeyValues` takes an `icon` and a `hint` for a line, and `layout="grid"` puts each label over its value in as many
columns as fit, as the run details of the Background Jobs page do:

![Empty states for a page, a card and a chart](../startsharp/features/img/component-empty-state.webp)

```tsx
<EmptyState icon="fa fa-exclamation-triangle" tone="danger" title="Couldn't load the customers" onRetry={() => load()} />
<KeyValues layout="grid" items={[["Order", "#11074"], ["Shipper", "Speedy Express"], { label: "Ship to", value: address, wide: true }]} />
```

## Settings That Explain Themselves (StartSharp)

The Settings page now shows what each setting does under its name, instead of only in a tooltip, and a bar at the bottom while you have
unsaved changes, with *Save* and *Discard changes*, so you don't have to scroll to the end of a long group. My Account lists how you sign in
the same way. Use the two components on your own pages:

![The settings page with unsaved changes](../startsharp/features/img/settings-save-bar.webp)

```tsx
<Card title="Orders" flush>
    <SettingRow title="Email confirmations" text="Customers get an email when their order is confirmed.">
        <input type="checkbox" onChange={() => bar.update({ unsaved: true })} />
    </SettingRow>
    <SaveBar attached ref={el => bar = el} onSave={() => save()} onDiscard={() => load()} />
</Card>
```

The roles, users and translations pages have the same bar now. For a choice that needs some explaining, there is `SelectableCards`, which the
export, *Copy permissions* and *Cancel meeting* dialogs use:

![Shipping options as cards](../startsharp/features/img/component-selectable-cards.webp)

```tsx
<SelectableCards label="Shipping" value="standard" onChange={value => setShipping(value)} items={[
    { value: "standard", title: "Standard", text: "3 to 5 days, free", icon: "fa fa-truck" },
    { value: "express", title: "Express", text: "Tomorrow, $12", icon: "fa fa-rocket" }
]} />
```

## Run Histories (StartSharp)

See at a glance how a background job has been doing. The *Last run* column of the Background Jobs page now shows the last 20 runs of each
schedule as a row of small blocks in their colors, and a click on one opens its run. The new `StatusHistory` component draws such rows for
your own pages, e.g. the uptime of a month:

![The last runs of each background job](../startsharp/features/img/background-job-history.webp)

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

## Security Fixes

This release fixes security problems, so please update soon, and take the template changes below too:

- **Email client (StartSharp):** fixed received emails that could run script in the page. Emails are now filtered on the server and shown in
  a sandboxed frame. Their links and images can't point to pages of your application either.
- **Links in emails:** fixed links, e.g. to reset a password, that used the host name in the request, which its sender can choose. They now
  use your `EnvironmentSettings:SiteExternalUrl` setting first.
- **Datasets (Enterprise):** fixed column aliases that could add their own SQL to the query of a dataset.
- **MySQL:** fixed the escaping of backslashes in very long lists of strings, which are written into the query.
- **Stored passwords:** passwords now have a slow hash, so someone who gets a copy of your users table can't guess them quickly. Your users notice
  nothing: the old hashes are renewed when they sign in. See [Password Hashing](../framework/accounts.md#password-hashing).
- **Activation links:** fixed a sign-up with someone else's email address, which the owner of the address could activate for a stranger. The link
  now opens the sign-in page, and the password activates the account. It works once, and never brings back a user you deactivated.
- **Renamed and deactivated users:** fixed sessions and tokens that went on with the old username. In Serene, a user you deactivate or delete is now
  signed out too.
- **Memory and processor use:** fixed failed logins with made-up usernames that stayed in the memory, small image files that took gigabytes
  when opened, and long email addresses and broken image addresses in emails that kept a processor busy.
- **Roles:** fixed a role that got the permissions of another one by taking its name or key. Every role now needs its own.
- **Two-factor authentication (StartSharp):** fixed the limit of wrong codes, which started again with each new code. A user now has 10 tries in
  15 minutes, which you can change. Codes by email always go to the address your user verified.
- **Default admin password:** fixed live sites that went on with the `admin` password of a new project, which is in our docs. You now have to change it at
  the first sign-in, except in development, and the log warns you until you do.
- **Account lockout:** fixed wrong passwords from a stranger that locked your user out everywhere. The limit of 50 in 30 minutes is now for each address
  they come from, with a limit of 500 for all of them together.
- **Signing up with an external account (StartSharp):** fixed a sign-up with someone else's email address, which kept its external login after the owner of
  the address clicked the activation link. The login is now linked only for someone who has both.
- **Accounts:** fixed the sign-in page, which told anyone that an account is not active, setting a first password without proving who you are, a user manager who could take a free super admin username, and an
  impersonated session that went on after the administrator behind it was deactivated.
- **Background jobs (StartSharp):** fixed a job administrator who could run a report as someone else. Only a super admin can now choose another
  user for a schedule, or take one away, and nobody can save a schedule during an impersonation.
- **Password reset:** fixed endless reset emails to the same person. A user now gets up to 3 in 15 minutes, and the last link keeps working.
- **OpenID server (StartSharp):** fixed access tokens that still worked for up to an hour after you deactivated the user or revoked them. Apps can't be
  authorized during an impersonation anymore, and the token endpoint has a rate limit.
- **IIS (Serene):** fixed the `web.config` of the template, which could run your published site in the `Development` environment.
- **AI assistant (Business):** fixed list filters by fields you didn't include, which were sent to the AI provider.
- **Audit log and Data Explorer (StartSharp):** fixed a record history that could give away hidden details, and sensitive tables that were only
  hidden in the `dbo` and `public` schemas.
- **Uploaded files (StartSharp):** fixed files of a record that any signed-in user with the address could open. In new projects, they are now private to
  the users who can open the record, and you choose the fields that are for others too, like product images. Meeting files are private in every project.
- **File Explorer sample (StartSharp):** fixed listing files out of its root folder.

## Breaking Changes and Upgrading

- **Set `EnvironmentSettings:SiteExternalUrl` in production** to the public address of your site, e.g. `https://myapp.example.com/`. If it is
  already set, check that it is right, as the links in emails and the pages that reports load now use it instead of the host of the current
  request. Your log has a warning when it is missing and `AllowedHosts` allows any host.
- In an existing project, take the changes of `SkiaSharpImageProcessor.cs` (the `MaxPixels` limit), `UserPasswordValidator.cs` (the longest
  username, the username of the default super admin), `AccountPage.cs` and `AccountPage.SignUp.cs` (the size of the requests, the usernames of
  super admins), `RoleSaveHandler.cs` and `RoleHelper.cs` (the unique roles), and `UserSaveHandler.cs` (the usernames of super admins). In
  StartSharp, also take `FakeSMSService.cs`. These files are in your project, not in the packages.
- **Remove the environment from `web.config` (Serene):** delete the whole `<environmentVariables>` element in the `web.config` of your
  project, and check the one on your server. Your local runs get the environment from `launchSettings.json`.
- **Make your uploaded files private (StartSharp):** an existing project keeps its settings, so do this yourself.
  1. Add `[FileReadPermission("*")]` to the upload fields whose files are for visitors too, like the product images of a shop, and
     `[FileReadPermission("?")]` to the ones that all signed-in users see.
  2. Add `[FileReadAccess(AllowOwnUser = true)]` to `UserImage` in `UserRow.cs`, so your users can see their own picture. If you show the pictures of
     the others too, e.g. next to their names, use `[FileReadPermission("?")]` in place of it.
  3. In `appsettings.json`, set `DefaultPermission` to `DENY` and `MissingMetadataPermission` to `?` in the `FileReadAccess` section.

  See [File Read Access](../services/upload.md#file-read-access). If you already have a `MissingMetadataPermission`, it now also applies to files that
  only have their original name in the metadata, and not a record.
- The product images of the Northwind sample are now public in StartSharp: anyone who has the address of one can open it, even without signing in. If you
  keep private images there, set `PathPermissions` in the `FileReadAccess` section to `^public/:*;^temporary/:*;^ProductImage/:?`, which has the
  default rules too.
- If you use the OpenID server, each request with an access token now reads its record from the database. Apps must sign in again after a user
  is renamed.
- If many people use your OpenID server from the same IP address, raise the limit of `/connect/token` in the `Paths` of the `AccountRateLimit`
  section. It is 60 requests per minute.
- Data Explorer now hides tables like `sales.Users` too. To show them, set `UseDefaultExcludeTables` to `false` for the connection and list the tables
  to hide in `ExcludeTablesRegex`. `DefaultSensitiveTableRegistry.DefaultSchemas` is obsolete.
- **Change the default `admin` password on your live sites now**, if one still has it. To let the application require that, take these changes of the
  templates. Development stays as it is:
  - Add `Modules/Common/AppServices/DefaultPassword.cs`, and take the changes of `UserRetrieveService.cs` and `Startup.cs`.
  - In Serene, also take the changes of `UserDefinition.cs` and `AccountPage.cs`.
- **To get the slow password hashes and the safer activation links in an existing project**, take the changes of all these files together. With only some
  of them, users can be locked out. An update of the packages alone changes nothing here.
  - `Startup.cs` (`services.AddPasswordHashing()`), `UserPasswordValidator.cs`, `DefaultPassword.cs`, `UserRetrieveService.cs`, `UserDefinition.cs`,
    `UserSaveHandler.cs` and `UserHelper.cs`.
  - `AccountPage.cs`, `AccountPage.SignUp.cs`, `SignUpForm.cs`, `SignUpFormTexts.cs`, `LoginRequest.cs`, `LoginPage.tsx`, and also `LoginPageModel.cs`
    (StartSharp) or `LoginPage.cshtml` (Serene).
- **Take a backup of your users table before that.** An older version of your application can't check a renewed hash, so if you go back to one, the
  users who signed in meanwhile need a password reset. If you have several servers, update all of them before your users sign in, and first
  update any other application that checks passwords in the same table.
- To sign out deactivated, deleted and renamed users in an existing Serene project, add `services.AddSignInCookieValidation()` to `Startup.cs`, after
  `AddCookie`.
- If you change someone's username, they must sign in again.
- `UserHelper.CalculateHash` and `UserHelper.GenerateHash` are obsolete. Use `IPasswordHashService` if your code creates users or checks passwords.
- To limit the wrong passwords for each address in an existing project, take the new changes of `UserPasswordValidator.cs`. If your site is behind a proxy or a
  CDN, check its [forwarded headers](../framework/security.md#forwarded-headers), else all of your visitors seem to have the same address.
- If your users can sign up with an external account (StartSharp), add `Modules/Administration/UserExternalLogin/PendingExternalLogin.cs`, and take the changes
  of `OpenIdClientController.cs` and `AccountPage.SignUp.cs`, all together.
- If your automated tests or scripts sign in to a server outside development with the default password, give their user another password first.
- **Check your roles** for two with the same key or name, ignoring case. A role without a key is known by its name. Members of both have the
  permissions of both, and the new check only stops new ones.
- **Two-factor authentication by SMS (StartSharp):** register `FakeSMSService` only in development, as `Startup.cs` of the template now does. In
  production, register your own `ISMSService`. Without one, the method is not available, and a user who has only this method signs in with the
  password alone.
- To let someone who is not a super admin choose the user that a background job runs as, set `BackgroundJobs:AssignOwnerPermission` to a permission.
- To add a new super admin, create the user first and then add the username to `PermissionService:SuperAdmins`, or create it as a super admin.
- If your code creates a `RoleSaveHandler` itself, e.g. in a test, pass it an `IPermissionGrantValidator` (StartSharp).
- Images with more than 100 million pixels are now refused. Set `MaxPixels` of `SkiaSharpImageProcessor` if your users need larger ones.
- In an existing project, take these changes of the templates to get the skip link, zoom and dark printing; the style rules work without them:
  - In `Views/Shared/_LayoutHead.cshtml`, remove `maximum-scale=1, user-scalable=no` from the `viewport` meta tag.
  - In `Views/Shared/_Layout.cshtml`, add `@inject ITextLocalizer Localizer` at the top, put
    `<a class="s-skip-link" href="#s-main-content">@SiteLayoutTexts.SkipToContent.ToString(Localizer)</a>` before the sidebar partial, and give
    the `<section class="content">` in `<main>` the `s-skip-target` class, `id="s-main-content"` and `tabindex="-1"`.
  - Add `SkipToContent = "Skip to content"` to `texts/SiteLayoutTexts.cs`.
  - Copy `Modules/Common/script-init/layout-init.ts` and import it in `script-init/index.ts` (StartSharp), or the end of `Modules/Common/ScriptInit.ts` (Serene), which
    moves the focus for the skip link and prints a dark theme in light colors.
- In an existing project, take the changes of `SignUpPage.tsx` for the password rules on the sign up page, which had none in the browser. In
  StartSharp, take the ones of `LoginPage.tsx` and `LoginPage.css` for the boxes of the two-factor code. The other pages are in the packages.
- The sign up page and the user dialog of new Serene projects check the `Membership` password rules, as changing a password does, and not only
  that a password has six characters. For an existing one, take the changes of `UserSaveHandler.cs`, `AccountPage.SignUp.cs`, `UserHelper.cs`,
  `UserDialog.ts` and `SignUpPage.tsx`.
- `RequireNonAlphanumeric` no longer accepts a digit as the symbol in the browser. The server never did.
- If your own CSS has a rule for `prefers-reduced-motion` that only turns an animation or a transition off, you can remove it.
