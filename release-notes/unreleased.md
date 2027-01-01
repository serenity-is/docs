# Unreleased

## Upgrade Notes

- Users may see dates and numbers in another format than before. If a language has no region and no *Formats* on the Languages page, e.g. `en`, a
  browser that asks for `en-GB` now gets `31/12/2026` instead of `12/31/2026`. To have the same formats for everyone, set the *Formats* of the
  language, or `Localization:UseBrowserRegion` to `false`, see
  [Translations and Languages](../startsharp/features/translations-languages.md#date-and-number-formats) (StartSharp).
- To keep the language of the users in the database, add `app.UseLanguagePreferences()` after `app.UseAuthentication()` in `Startup.cs`, and
  after `UseOpenIdServer(app)` if you have it. Without it, the
  language is only in the cookie of the browser, as before (StartSharp).
- To have the language menu on your login page, take over `_LanguageMenu.cshtml`, its line in `LoginPage.cshtml`, and the style in `LoginPage.css`
  (StartSharp).
- If your application lists its cookies, e.g. in a cookie policy, add `FormatPreference` and `LanguageOwner` (StartSharp).
- If you use or implement `IUserLanguageStore`, its `GetCultures` can now return null for each of the two cultures. Use `SiteCultures.Resolve` for the
  defaults (StartSharp).
- To have the new limits for fitting columns in your project, take over the `gridDefaults.forceFitLimits` line in `script-init/sleekgrid-init.ts`
  (StartSharp).

- A `Min` or `Max` in the `Width` attribute of a column now comes before the limits for fitting columns, also with the ones you have now. A column with
  `[Width(200, Min = 50)]` can shrink to 50px. Remove the `Min` if it should not, or use `MinRatio` (StartSharp).
- Each `DataGrid` has its own editor lock. If your code uses `GlobalEditorLock` for one, e.g. to commit the edit before saving, use
  `grid.sleekGrid.getEditorLock()` instead, see [EditorLock](../grids/cell-editing.md#editorlock).

## The Language of the User in Every Browser (StartSharp)

The language that a user picks is now kept with the user, not only in the browser. They have it wherever they sign in, and in the emails they get. The
login page has a language menu, too. See
[Which Language a User Sees](../startsharp/features/translations-languages.md#which-language-a-user-sees).

## Date and Number Format of the User (StartSharp)

On the My Account page, users can choose the format of dates and numbers apart from the language, e.g. English texts with `31/12/2026`, or with a
decimal comma. The names of the months stay in the language of the texts.

## Date and Number Formats of the User's Region (StartSharp)

A site no longer needs a separate `en-GB` language for users who read English but expect day-first dates. The texts are in the language of the site,
and the dates and numbers in the format of the browser's region. The emails of the notifications have the same formats.

## Better Column Fitting

When the columns are fit to the width of a grid, e.g. with *Fit Columns to View* in the header menu, long texts now give way first, and dates,
numbers and check boxes are not cut. Columns also shrink a bit before the grid scrolls, and grow more on a wide screen (StartSharp).

Use the new properties of the `Width` attribute where you want something else:

```csharp
[Width(200, Fit = ColumnFit.Flexible, MinRatio = 0.5)]
public string? Notes { get; set; }
```

See [Which Columns Shrink and Grow First](../grids/creating-grids.md#which-columns-shrink-and-grow-first).

## Other Improvements

- Auto sized grid columns are narrower, as the filter and menu buttons of the headers no longer take room while they are only shown on hover. Set
  `AutoColumnWidthMixin.defaultOptions.ignoreHoverButtons = false` to go back (StartSharp).
