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

| Setting | Default | What it is |
| --- | --- | --- |
| `Enabled` | `false` | Shows the AI buttons. The setting is read when the application starts. |
| `Endpoint` | `https://api.openai.com/v1/` | The address of the API. |
| `ApiKey` | | The key of the API. |
| `Model` | `gpt-4o-mini` | The model that translates. |
| `Headers` | | More HTTP headers to send, if the service needs them. |
| `UseStructuredOutput` | `false` | Asks for an answer in a JSON schema. Turn it on if the model supports it. |
| `BatchSize` | `1` | The number of texts in one request. |
| `ParallelRequests` | `1` | The number of requests that run at the same time. |

*AI Translate* translates all the texts that have no translation, and the button in a row translates that one. The results
are unsaved changes, so read them before you save. The texts of your application are sent to the service you choose.

The same setting adds a translate button to the *Localizations* tab of the entity dialogs, for the
[translations of your data](../../services/data-localization.md).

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
| Formats | The culture of the dates and numbers, e.g. `en-GB` for English with British dates. When empty, it is the usual one for the language, e.g. `en-US` for `en`. |
| On / Off | Users can choose a language only while it is on. You can translate one that is off, and turn it on when it is ready. |

- *Translate* opens the Translations page for the language.
- The *Preview* on the right shows a sample page in the selected language, with its date and number formats. *Mark fallback
  texts* marks the texts that are not translated yet.
- When you delete a language, its custom translations stay in their file. They come back if you add it again.

You can't delete the default language or the base language, or turn the default one off.

## Which Language a User Sees

The first one of these that is on:

1. The language the user chose in the menu. It is kept in the `LanguagePreference` cookie.
2. The languages of the browser, in their order. A browser that asks for `de-AT` gets `de` if there is no `de-AT`.
3. The default language, then the base language of the settings:

```json
"Localization": {
  "BaseLanguage": "en",
  "DefaultLanguage": "tr"
}
```

The base language is the one that the texts in your code are written in, see
[The Base Language](../../framework/localization.md#the-base-language). These two can't be changed on the page.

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
