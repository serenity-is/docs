# AI Assistant

The assistant answers the questions of your users about the records of the application, e.g. "Who are our top 5 customers by
order total?". It opens beside the page from a button in the header.

![The assistant beside the customers page, with a table of the top 5 customers by order total](../../release-notes/img/10.17.0/ai-assistant.png)

It only reads. It can find, sort, count, group and add up records, but it can't change anything, and it has no access to
SQL, files or the web. It is told to turn down questions that are not about the application.

The assistant is in the `Serenity.Pro.BusinessExtensions` package, which needs the `Business` level or above. It is off until you
choose a model for it.

The package also has the authenticator app for [two-factor authentication](two-factor-auth.md). If you use it only for that, turn the
assistant off under `FeatureToggles` in `appsettings.json`. A project created without the *AI Assistant* option already has it off,
in `Initialization/Startup.FeatureToggles.cs`.
This also leaves out its permission, its table and its service:

```json
"FeatureToggles": {
  "AIAssistant": false
}
```

## The Panel

- An answer appears as it is written, and can be stopped. It is in the language of the question.
- The records in an answer are links that open their dialogs, for the users who can open them.
- The assistant knows the page: the list with its filter, the checked records, the highlighted one, and the record of the open
  dialog. The chip in the question box shows what it knows. It sees a record as it is saved, not the unsaved changes in the
  form.
- A question about "these orders" is answered from the records in the list, with the same filter. If the list has a filter that
  only its own service knows, the assistant looks at all the records, and tells the user that.
- If the list is filtered by a field that the assistant can't read, e.g. one without `[AIAssistantInclude]`, the filter is not sent
  to the provider. The model is only told that there is one, and the server still applies it for "these orders".
- It can use up to 1000 checked records. The server finds them, so a large selection doesn't cost more tokens.
- The conversation goes on in the next page, with what is typed and not sent yet. It is kept in the tab
  of the browser only, and is not stored in the server.
- On a narrow screen the panel covers a part of the page, and all of it on a phone. Escape closes it.
- It can be used beside a modal dialog, which moves to make room for it. The dialogs of records have a button for it in their title
  bar. On a narrow screen without room for both, the panel closes when a dialog opens, and that button opens it again.
- Ctrl+J (Cmd+J on a Mac) opens it, also while typing in a form. Pressing it again closes it, and goes back to the form.

## Turning It On

The assistant works with Claude, and with any provider that has an OpenAI compatible chat completions API. The model has to
support tools. Describe the provider in the `AIConnections` section of `appsettings.json`, and choose it for the assistant:

```json
"AIConnections": {
  "Claude": {
    "Provider": "Claude",
    "Model": "claude-haiku-5-5",
    "ReasoningEffort": "low"
  }
},
"AIAssistant": {
  "Enabled": true,
  "AIConnection": "Claude"
}
```

Keep the key out of this file, in the user secrets or an environment variable with the name of the connection, e.g.
`AIConnections__Claude__ApiKey`.

Then give the **AI Assistant** permission (`AIAssistant:Use`) to the users or roles. The button is only there for the users
who have it. No role has it by default, as each question costs something and sends data to the provider.

> What a user asks, the filter of the list (when it is only by the fields that the assistant can read), and the records that are read to answer it, are sent to the provider of the model. Check its terms for how
> it stores and uses them before you turn the assistant on. The panel tells the users about it too.

## AI Connections

You can have as many connections as you like, also more than one for a provider:

```json
"AIConnections": {
  "Claude": {
    "Provider": "Claude",
    "Model": "claude-haiku-5-5"
  },
  "Example": {
    "Endpoint": "https://ai.example.com/v1/",
    "Model": "the-model"
  },
  "Local": {
    "Endpoint": "http://localhost:11434/v1/",
    "Model": "a-local-model"
  }
}
```

| Setting | What it is |
| --- | --- |
| `Provider` | The kind of the API: `OpenAI` (default), also for the compatible ones, or `Claude`. |
| `Endpoint` | The address of the API. Leave it out for OpenAI and Claude themselves. |
| `ApiKey` | The key of the API. A server of your own may not need one. |
| `Model` | The name of the model. |
| `ReasoningEffort` | How much the model thinks, e.g. `low`, for the models that have it. |
| `Headers` | More HTTP headers to send with each request. |
| `ExtraBody` | More fields for the body of each request, see [Limits](#limits). |

The assistant and [AI translation](translations-languages.md#ai-translation) choose one by its name, with their `AIConnection`
setting. Each key has its own name, so changing the model or the provider never sends the key of one to another:

```
AIConnections__Claude__ApiKey
AIConnections__Example__ApiKey
```

Use only letters, digits and underscores in the names, so that they work in environment variables. To have a different key for
each application, start the variable with the name of your project, e.g. `StartSharp_AIConnections__Claude__ApiKey`, see
[Environment Variables](../../framework/configuration.md#environment-variables).

`ApiKey` can also name an environment variable that your computer already has, with a `$`, e.g. while developing:

```json
"Example": {
  "Endpoint": "https://ai.example.com/v1/",
  "Model": "the-model",
  "ApiKey": "$EXAMPLE_API_KEY"
}
```

`${EXAMPLE_API_KEY}` is the same. It works for the values in `Headers` too, but not in other settings, and only as the whole
value. If there is no variable with the name, the key or the header is not sent, and the log tells its name.

Other programs can use such a variable too. For example, Claude Code in a terminal can use
`ANTHROPIC_API_KEY` instead of your subscription, so choose another name for the key of the application. Prefer a key for each
application in production, so that you can see its cost and replace it alone.

- A `Model` or an `ExtraBody` field in the section of the feature comes before the one of the connection. For the assistant,
  `ReasoningEffort` too.
- If there is no connection with the name, nothing is sent, and the log tells the names that there are. The assistant is off then, and also without a model.

Some models of OpenAI, e.g. `gpt-6-luna`, can only use tools in the chat completions API when they don't think. Set
`"ReasoningEffort": "none"` in the connection for them, as they think by default:

```json
"OpenAI": {
  "Provider": "OpenAI",
  "Model": "gpt-6-luna",
  "ReasoningEffort": "none"
}
```

Claude also has an OpenAI compatible API, but prefer `"Provider": "Claude"` for the assistant. It has the thinking levels, and what
is sent again with each call for a question, e.g. the instructions, costs less. AI translation always uses the compatible one.

## What It Can Read

Nothing is readable until you choose it. Add `[AIAssistantData]` to a row, and `[AIAssistantInclude]` to its properties:

```csharp
[AIAssistantData(Description = "An order is late when it has no shipped date and its required date has passed.")]
public sealed class OrderRow : Row<OrderRow.RowFields>, IIdRow, INameRow
{
    [DisplayText("Order Date"), AIAssistantInclude]
    public DateTime? OrderDate { get => fields.OrderDate[this]; set => fields.OrderDate[this] = value; }

    [DisplayText("Total"), AIAssistantInclude(Description = "Without the freight.")]
    public decimal? Total { get => fields.Total[this]; set => fields.Total[this] = value; }
```

The ID and the name are always included. The other properties are not sent, so search for `AIAssistantInclude` to see what is.
Use the descriptions for what the titles of the fields don't tell, e.g. when an order is late, or that a discount is an amount
and not a percentage. The model guesses what it is not told, so try it with the questions that your users ask.

Add the joined fields that users ask about too, e.g. the category of the product to the order details. The model can only group
one type at a time, so without them it has to combine several queries, and may run out of them.

For a row in a package, use `AddAIAssistantData` in `Startup.cs`:

```csharp
services.AddAIAssistantData<CustomerRow>(["CompanyName", "City", "Country"]);
```

The records come from the list handler of the row, as the user who asks. So the read permission of the row, the read
permissions of the fields, and the filters of your list handlers and behaviors, e.g. for multi-tenancy, apply. The totals are
calculated by the database from all the records that match, not by the model.

> A check that is only in the endpoint does not apply, e.g. another permission on its `List` action or a filter that it adds to
> the request. Move it to the list handler, or don't add the attribute to that row.

To leave out a type without changing the code, add its key to `DisabledData`, e.g. `"DisabledData": ["Northwind.Customer"]`.

## Limits

The limits are for each user, and for the whole site:

| Setting | Default | |
|---|---|---|
| `QuestionsPerMinute` | `10` | Questions of a user in a minute. |
| `UserTokensPerDay` | `300000` | Tokens that a user can use in a day (UTC). |
| `SiteTokensPerDay` | `5000000` | Tokens that all the users can use in a day (UTC). |
| `UserConcurrency` | `2` | Questions of a user that are answered at the same time. |
| `SiteConcurrency` | `20` | Questions that are answered at the same time. |
| `UsageRetentionDays` | `400` | Days that the usage of the users is kept, or 0 for always. |
| `LimitByAddress` | `false` | Uses the IP address instead of the user, for a site whose visitors share a user. |
| `MaxQuestionLength` | `2000` | Characters in a question. |
| `MaxHistoryLength` | `8000` | Characters of the earlier messages that are sent with a question. |
| `MaxOutputTokens` | `4000` | Tokens that the model can write in a call, including what it thinks. |
| `MaxModelCalls` | `5` | Calls to the model for a question. |
| `MaxToolCalls` | `8` | Queries for a question. |
| `MaxToolResultLength` | `12000` | Characters of the records that a query gives to the model. |
| `QueryTimeout` | `15` | Seconds that a query can take. |
| `Timeout` | `120` | Seconds that a question can take. |

`0` means no limit for the first five. The daily ones are in the `ast_Usage` table, so they are shared by the servers of a
web farm. The others are for each process. Set a spending limit at the provider too.

With `LimitByAddress` behind a proxy, configure the forwarded headers, or all the visitors have the address of the proxy.

Set `ReasoningEffort`, e.g. to `"low"`, for models that have it, in the connection or in the `AIAssistant` section. With Claude, it is
sent as the effort, which Haiku 4.5 doesn't have. The thinking is a part of `MaxOutputTokens`, so raise that if answers are cut
short.

The `Headers` of the connection are sent to the provider with each request. An `opencode.ai` address gets the `x-opencode-session` header by itself.

`ExtraBody` of the connection adds fields to the body of each request, for what only your provider has. Write an object or a list as JSON in a
text. For example, this turns off the thinking of Claude Haiku 5.5, with both kinds of its API:

```json
"ExtraBody": {
  "thinking": "{ \"type\": \"disabled\" }"
}
```

It can't change the fields that the assistant sets itself, e.g. the model or the token limit.

## Customization

- **About your application.** Put what the model should know in `Instructions`, e.g. what the business does and the terms that
  it uses.
- **Suggested questions.** They are in `Modules/Common/script-init/aiassistant-init.ts`:

  ```ts
  AIAssistant.enable({
      suggestions: [{ text: "Which orders are late?", icon: "fa-clock-o" }]
  });
  ```

  The icon is optional, and a suggestion can also be only a text.

- **Shortcut.** Add `shortcut: "mod+i"` to the same options to use Ctrl+I (Cmd+I), or `shortcut: false` for none. It needs Ctrl,
  Alt or Cmd, as it works while the user types.
- **Opening it from a page.** `AIAssistant.open("Why is this order late?")` opens the panel with a question, which the user can
  change before sending it.
- **Another API.** Register a keyed `IChatClient` of `Microsoft.Extensions.AI`, e.g. the one of a provider's SDK, before
  `AddAIAssistant()`:

  ```csharp
  services.AddKeyedSingleton<IChatClient>(AIAssistantServiceCollectionExtensions.ChatClientKey, (sp, key) => ...);
  ```

- **Your own tools.** Implement `IAIAssistantTool` to let the model read something that is not in a row, and register it with
  `services.AddAIAssistantTool<TTool>()`. A text in a record can try to mislead the model, so a tool has to check the
  permissions of the user and its arguments as a service does, and should only read.

## Adding It to an Existing Project

1. Add the `Serenity.Pro.BusinessExtensions` package to the project, and its scripts to `package.json` as
   `@serenity-is/pro.businessextensions`, like the other packages. Add `AIAssistant` to the `Features` in `sergen.json`.
2. Add `services.AddAIAssistant();` to `Startup.cs`. The table of the limits is created by a migration.
3. Add `Modules/Common/script-init/aiassistant-init.ts` from the template, and import it in the `index.ts` beside it.
4. Add the button with the `s-assistant-toggle` class to the header in `Views/Shared/_Sidebar.cshtml`, as in the template.
5. Add `[AIAssistantData]` to your rows and `[AIAssistantInclude]` to their properties, and the settings above.
