[@serenity-is/corelib](../README.md) / TranslateTextsResult

# Type Alias: TranslateTextsResult

> **TranslateTextsResult** = `object`

Defined in: [src/base/localtext.ts](https://github.com/serenity-is/serenity/blob/master/packages/corelib/src/base/localtext.ts)

Result returned by [TranslationConfig.translateTexts](../variables/TranslationConfig.md#translatetexts) containing translated entries.

## Properties

### Translations?

> `optional` **Translations**: `object`[]

An array of resulting translations

#### Type Declaration

##### TargetLanguageID?

`string`

The target language ID

##### TextKey?

`string`

The text key that was translated

##### TranslatedText?

`string`

The translated text
