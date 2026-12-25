# Unreleased

## TypeScript in Visual Studio With pnpm

If you use pnpm, Visual Studio may show the error *Activating language client: ... The system cannot find the file specified*, and give no
help in TypeScript files. It looks for the server of TypeScript 7 in a folder where pnpm doesn't put it. New projects have a setting for this.
In an existing project, add it to `pnpm-workspace.yaml`, run `pnpm install`, and restart Visual Studio:

```yaml
publicHoistPattern:
  - "@typescript/typescript-*"
```

Projects that use npm don't need this.

## Bug Fixes

- Date editors show a message for a text that starts with a T, e.g. `Tomorrow`, instead of taking it as empty.
- A service lookup that sorts its items in the browser uses the right field if its name ends with `Desc` or `Asc`, e.g. `ItemDesc`.
