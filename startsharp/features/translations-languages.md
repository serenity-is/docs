# Translations and Languages

StartSharp has two pages in the Administration menu for the languages of your application. The **Languages** page lists the
languages that users can choose, and how much of each is translated. On the **Translations** page you translate the texts,
without changing the code or restarting the application.

This page is about the two pages. For the text keys, the JSON files and how the texts are found, see
[Localization](../../framework/localization.md). To translate the data in your tables, e.g. the names of product
categories, see [Data Localization](../../services/data-localization.md).

## The Translations Page

The page shows each text in the source language on the left, with a box for its translation on the right.

![The translations page editing German texts side by side with English](../../release-notes/img/10.8.0/translations-page.png)

Choose the target language, and type the translations. You can save one row with Ctrl+Enter, or all the changes with *Save
all*. The users see the new texts the next time they open a page.

| Key | What it does |
| --- | --- |
| Enter or Tab | Goes to the next text that is not translated. |
| Shift+Enter | Adds a new line to the text. |
| Alt+Up, Alt+Down | Goes to the text above or below. |
| Ctrl+Enter | Saves the row. |
| Esc | Takes back the change in the row. |

To find a text, search by its key or its text, choose an assembly, or click one of the first parts of the keys, e.g. *Db* or
*Navigation*. You can also show only some of the texts:

- **Untranslated** and **Translated**.
- **Custom:** the translations that were saved on this page, instead of the ones that come with the application.
- **Changed:** your edits that are not saved yet, and the texts you have just saved.
- **Issues:** the translations whose placeholders, e.g. `{0}`, are not the same as the ones in the source text. Fix these, as
  a missing placeholder means that a name or a number is not shown.

### Built-in and Custom Translations

A *built-in* translation comes with your application or a Serenity package, in a JSON file that is compiled into the
assembly. When you change one on this page, yours becomes a *custom* translation and is used instead. *Reset to the
built-in translation* removes it.

The custom translations are saved in `App_Data/texts/user.texts.<language>.json`, e.g. `user.texts.de.json`:

- Keep this folder when you publish a new version. Otherwise the custom translations are lost.
- To make a translation part of your application, move it from this file to the `texts/resources/site.texts.<language>.json`
  file of your project. You can then keep it in source control.
- The file is only on the server that saved it. If your application runs on several servers, translate in one place, and
  publish the texts with the application.

### Export and Import

*Export* downloads the texts of the target language as a JSON file, with the custom translations only or with all of them.
You can send this file to a translator, or copy the translations to another installation.

*Import* reads such a file, and first shows what will change: the new and updated texts, the ones with placeholder problems,
and the keys your application doesn't have. The changes are not saved until you click *Save all*, so you can check them in
the list.

### AI Translation

The page can translate the texts with an AI service that has an OpenAI compatible API. It is off by default. Turn it on in
`appsettings.json`:

```json
"Translation": {
  "Enabled": true,
  "Endpoint": "https://api.openai.com/v1/",
  "Model": "gpt-4o-mini",
  "BatchSize": 10,
  "ParallelRequests": 2
}
```

Don't keep the API key in this file. Set it in an environment variable named `Translation__ApiKey`, or in the user secrets
while developing.

If you use more than one provider or model, describe them in the `AIConnections` section, and choose one by its name. Each has
its own key then, so they can't be mixed up. See [AI Connections](ai-assistant.md#ai-connections).

```json
"Translation": {
  "Enabled": true,
  "AIConnection": "Claude"
}
```

Without a connection, change the key together with the endpoint. A key of Claude is never sent to another provider in that case, and
no other key is sent to Claude. The log has the reason.

| Setting | Default | What it is |
| --- | --- | --- |
| `Enabled` | `false` | Shows the AI buttons. The setting is read when the application starts. |
| `AIConnection` | | The name of the connection to use. `Endpoint`, `ApiKey` and `Headers` are not used then, and a warning is logged if they are set here. |
| `Endpoint` | `https://api.openai.com/v1/` | The address of the API. |
| `ApiKey` | | The key of the API. |
| `Model` | `gpt-4o-mini` | The model that translates. |
| `Headers` | | More HTTP headers to send, if the service needs them. |
| `ExtraBody` | | More fields for the body of the requests, e.g. to turn thinking off. See [AI Assistant](ai-assistant.md#limits). |
| `UseStructuredOutput` | `false` | Asks for an answer in a JSON schema. Turn it on if the model supports it. |
| `BatchSize` | `1` | The number of texts in one request. |
| `ParallelRequests` | `1` | The number of requests that run at the same time. |

*AI Translate* translates all the texts that have no translation, and the button in a row translates that one. The results
are unsaved changes, so read them before you save. The texts of your application are sent to the service you choose.

The same setting adds a translate button to the *Localizations* tab of the entity dialogs, for the
[translations of your data](../../services/data-localization.md).

#### Limits

Everyone with the translation permission can use the AI service, and there are no limits by default. To control the cost,
add these to the `Translation` section:

```json
"RequestsPerMinute": 30,
"MaxTextsPerRequest": 20,
"MaxTextLength": 2000,
"MaxOutputTokens": 4000,
"SiteCharactersPerDay": 5000000
```

| Setting | What it is |
| --- | --- |
| `RequestsPerMinute` | Requests of a user in a minute. |
| `LimitByAddress` | Set to `true` to use the IP address instead of the user, for a site whose visitors share a user. |
| `MaxTextsPerRequest` | Texts in one request. Don't set it lower than `BatchSize`. |
| `MaxTextLength` | Characters in a text. |
| `MaxOutputTokens` | Tokens the model can write for a text, including the ones it thinks with. A translation that is cut is refused. |
| `SiteCharactersPerDay` | Characters all users can translate in a day (UTC). Each text counts for 1,500 more, for the instructions sent with it. |

`0` means no limit. The counters are in memory, so they start again with the application, and each server has its own. Set a
spending limit at the provider too. With `LimitByAddress` behind a proxy, configure the forwarded headers, or all the
visitors have the address of the proxy.

*AI Translate* stops when it reaches the limit of the minute or the day, and keeps the texts translated so far.

The limits are not applied to your own `ITranslateTextHandler`.

To translate in another way, e.g. with a translation service that has its own API, register your own
`ITranslateTextHandler` before `AddAITextTranslation`.

## The Languages Page

![The languages page with the translated share of each language and the preview of a sample page](../../release-notes/img/10.8.0/languages-page.png)

Each language has these settings:

| Field | What it is |
| --- | --- |
| Language | The code of the language, e.g. `de` or `pt-BR`. |
| Name | The name in the language menu. |
| Fallback language | The language to show when a text has no translation. When empty, `pt-BR` falls back to `pt`, and every language falls back to the base language last. |
| Formats | The culture of the dates and numbers, e.g. `en-GB` for English with British dates. When empty, it is the one of the user's browser or the usual one, see [Date and Number Formats](#date-and-number-formats). |
| On / Off | Users can choose a language only while it is on. You can translate one that is off, and turn it on when it is ready. |

- *Translate* opens the Translations page for the language.
- The *Preview* on the right shows a sample page in the selected language, with its date and number formats. *Mark fallback
  texts* marks the texts that are not translated yet.
- When you delete a language, its custom translations stay in their file. They come back if you add it again.

You can't delete the default language or the base language, or turn the default one off.

## Which Language a User Sees

The first one of these that is on:

1. The language the signed-in user chose in the menu. It is kept in the preferences of the user, so it is the same in every browser.
2. The language chosen in this browser, e.g. in the menu of the login page. It is kept in the `LanguagePreference` cookie.
3. The languages of the browser, in their order. A browser that asks for `de-AT` gets `de` if there is no `de-AT`.
4. The default language, then the base language of the settings:

```json
"Localization": {
  "BaseLanguage": "en",
  "DefaultLanguage": "tr"
}
```

The base language is the one that the texts in your code are written in, see
[The Base Language](../../framework/localization.md#the-base-language). These two can't be changed on the page.

After signing in, the language of the user comes before one that was just chosen on the login page. A user who has not chosen one yet gets
the one of the cookie as theirs when they sign in. The cookie then follows the choice of the user, so the login page has the same language after
signing out. If another user signs in with the same browser, the choice of the one before isn't taken for theirs; the `LanguageOwner` cookie, which
has no names in it, tells whose choice it was.

An administrator who [signs in as a user](login-as-user.md) keeps their own language, and doesn't change the one of the user.

The choices of the users need this line in `Startup.cs`, after `UseAuthentication`, and after `UseOpenIdServer` if your project has it, so that
requests with a token have the language of their user too. Without it, only the cookies are used:

```cs
app.UseAuthentication();
#if (OpenIddict)
UseOpenIdServer(app);
#endif
app.UseLanguagePreferences();
```

### Date and Number Formats

The first one of these is used:

1. The *Date and number format* that the user chose on the My Account page, e.g. for English texts with `31/12/2026`.
2. The *Formats* of the language on the Languages page.
3. The region of the browser, if it is of the same language. A browser that asks for `en-GB` gets British dates with the texts of `en`. This is
   only for languages without a region, so `de-DE` always has the German formats.
4. The usual one for the language, e.g. `en-US` for `en`.

With a format of another language, the names of the months and days are still in the language of the texts.

Users can choose from the formats of all regions that .NET knows, with the common ones first. To offer only some, set their cultures:

```json
"Localization": {
  "Formats": ["en-US", "en-GB", "de-DE"]
}
```

The emails of the notifications have the language and the formats that the user chose, or else last used. A PDF has the ones of the page it is made
from, and a scheduled report the ones of its schedule.

To have the same formats for all users of a language, set its *Formats*, or turn the third one off for all languages. Users can still choose another one:

```json
"Localization": {
  "UseBrowserRegion": false
}
```

### Reading the Language of a User

They are in the `UserPreferences` table with the type `Localization`: `Language` and `Culture`, and `LanguageChosen` and `CultureChosen`, which are `1` when
the user chose them. Without that, they are the ones the user last used:

```sql
SELECT u.Username, l.Value AS LanguageId, c.Value AS Culture
FROM Users u
LEFT JOIN UserPreferences l ON l.UserId = u.UserId AND l.PreferenceType = 'Localization' AND l.Name = 'Language'
LEFT JOIN UserPreferences c ON c.UserId = u.UserId AND c.PreferenceType = 'Localization' AND c.Name = 'Culture'
```

To keep them elsewhere, e.g. in your users table, register your own `IUserLanguageStore` before `AddSiteLocalization`.

### Formats in Your Code

If your code writes a date or number for another system, e.g. in a file or a script, format it with a fixed culture like
`CultureInfo.InvariantCulture`, as the current one depends on the user.

## Who Can Use the Pages

Both pages need the `Administration:Translation` permission.

## Without a Languages Table

The languages are in the `Languages` table, and `AppServices.SiteLanguages` reads them. If your application always has the
same languages, you can register a fixed list in `Startup.cs` in place of the `AddSiteLanguages` line:

```cs
services.AddSingleton<ISiteLanguages>(new StaticSiteLanguages(
    new SiteLanguage("en", Culture: "en-GB"),
    new SiteLanguage("de"),
    new SiteLanguage("pt-BR", FallbackLanguageId: "es")));

services.AddSiteLocalization(Configuration);
```

Then also remove the Languages page, and fill the language menu from this list.
