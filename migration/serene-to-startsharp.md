# Serene to StartSharp

This page shows how to turn a project created from the Serene template into a StartSharp project, so it gets the premium features: the Pro themes and widgets, user and role management, audit log, dashboards and the rest of your edition.

There are three ways:

- **With stargen** (recommended): the [stargen](stargen.md) tool merges the differences between the Serene and StartSharp templates into your project. You pick the features on a screen.
- **In place, with git**: the same by hand. The differences between the Serene and StartSharp templates are merged into your project, and your own code stays where it is. This brings everything StartSharp changes in the template files, including the files you customized.
- **A new StartSharp project**: you create a StartSharp project and copy your own modules into it. This is simpler when you mostly added your own modules and changed little of the template's code.

All start the same way:

- **Upgrade the Serene project to the latest version first**, see [Upgrading Your Project](upgrading.md). Switching templates and versions at the same time mixes two kinds of changes, which makes conflicts harder to read.
- **Configure the serenity.is package source**, see the [members dashboard](https://serenity.is/Dashboard). The `Serenity.Pro.*` packages and the StartSharp template come from there.
- **Use git**: commit your changes and create a branch, e.g. `git checkout -b startsharp`.

## With stargen

Run this in the folder of your web project, the one with `sergen.json`:

```powershell
dotnet tool update -g stargen
stargen --to-template startsharp
```

Choose the features in the browser, and click **Upgrade**. The project stays at its version. [Upgrading with Stargen](stargen.md) explains the options, the conflicts, and how to finish the rest by hand or with an AI agent. Then continue with [Build and test](#build-and-test).

## In place, with git

This works like [applying template changes](upgrading.md#step-2-apply-the-template-changes-with-git), but the "old" project is Serene and the "new" one is StartSharp, both at your version and with your project's name:

```powershell
dotnet new install Serene.Templates::10.14.0
dotnet new serene -n MyProject -o C:\Temp\template-old

dotnet new install Serenity.Pro.Templates::10.14.0
dotnet new startsharp -n MyProject -o C:\Temp\template-new
```

- **Demo modules:** if your project has no demo modules (no `Serenity.Demo.Northwind` package), pass `--DemoModules false` to Serene and `--demo-modules false` to StartSharp.
- **StartSharp features:** pick them with the switches of `dotnet new startsharp --help`, e.g. `--meeting false`. Your edition decides which you can use: Dashboards need Enterprise.

Then put the two projects into a temporary repository as two commits, and cherry-pick the second into your project:

```powershell
git init C:\Temp\template-changes
cd C:\Temp\template-changes

Copy-Item C:\Temp\template-old\MyProject.Web . -Recurse
git add -A
git commit -m "serene"
git tag template-old

git rm -r -q .
Copy-Item C:\Temp\template-new\MyProject.Web . -Recurse
git add -A
git commit -m "startsharp"
git tag template-new

cd C:\Path\To\Your\Repository
git fetch C:\Temp\template-changes "refs/tags/template-*:refs/tags/template-*"
git -c merge.conflictStyle=diff3 cherry-pick --no-commit template-new
```

Resolve the conflicts as described in [Upgrading Your Project](upgrading.md#step-2-apply-the-template-changes-with-git), then remove the tags with `git tag -d template-old template-new`.

The StartSharp template changes more files than an upgrade does, so expect more conflicts in the files you customized, like `Startup.cs`, `appsettings.json`, the navigation and the layout. In each, keep your additions and take StartSharp's version of the rest.

## A new StartSharp project

1. Create a StartSharp project at the same version, **with the same name** as your project, so namespaces match:

   ```powershell
   dotnet new install Serenity.Pro.Templates::10.14.0
   dotnet new startsharp -n MyProject -o C:\Temp\MyProject
   ```

2. Copy your own code into it:
   - your modules under `Modules/`, and their texts in the `texts` folder;
   - your migrations under `Migrations/`;
   - your sections and connection strings in `appsettings.json`;
   - the packages you added, in the `.csproj` and `package.json`;
   - your changes in shared files, e.g. service registrations in `Startup.cs` and navigation items.
3. Replace your project with the new one in your repository, so git shows what changed.

## Build and test

```powershell
npm install
dotnet build
```

Run the application against **a copy of your database** first. StartSharp's migrations add what it needs on the first start, e.g. the tables and columns for two-factor authentication, role keys and language settings. Then check sign in, your own pages, and the StartSharp features you want to use.

## Using an AI agent

Give this prompt to your AI agent, after filling in the first lines:

````markdown
Turn this Serene application into a StartSharp application, following
https://serenity.is/docs/migration/serene-to-startsharp (the "In place, with git" way).

- Web project: <path to MyProject.Web>
- StartSharp features to include: <e.g. all that my edition has, or a list>

How to work:
1. Check that git has no uncommitted changes, then create a branch named startsharp.
   If there are uncommitted changes, stop and tell me.
2. Find the Serenity version of the project. If it is not the latest, stop and tell me to
   upgrade it first, following https://serenity.is/docs/migration/upgrading
3. Check that the serenity.is package source is configured, so the Serenity.Pro packages and
   the StartSharp template can be installed. If it isn't, stop and tell me.
4. Create a fresh Serene project and a fresh StartSharp project, at the project's version and
   with its name, outside the repository, with the features above. Apply the difference
   between them to the project with git cherry-pick as the page describes.
5. Resolve the conflicts. Keep my changes and add StartSharp's to them. Where both can't be
   kept, or a conflict changes behavior, ask me. Don't re-add files I deleted.
6. Run npm install and dotnet build, and fix the build errors.
7. Build again until there are no errors, run the tests if there are any, and don't commit.
8. Finish with a summary: what changed, what you left and why, questions for me, and what to
   check in the running application. Don't run it against my real database.
````
