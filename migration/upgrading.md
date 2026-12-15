# Upgrading Your Project

Your project started as a copy of the StartSharp or Serene template, and it has been your code since then. Upgrading it to a new Serenity version has three parts:

1. **The template changes**: what changed in the template's own files between your version and the new one, e.g. `Startup.cs`, `appsettings.json`, the layout or the membership pages.
2. **The packages**: the new versions of the `Serenity.*` and `Serenity.Pro.*` packages and of the `sergen` tool.
3. **Your own code**: the breaking changes of the releases in between, which the release notes (see Release Notes in the navigation) list under "Breaking Changes" and "Upgrading".

Updating the packages alone (part 2) often builds, but it leaves your project on the old template, and some features of the new packages need the template's changes to work. This page shows how to bring all three in with git. The same steps work for StartSharp and Serene projects.

> **StartSharp customers:** the [stargen](stargen.md) tool does most of this for you. It merges the template changes, updates the packages, finds the places in your code to check, and writes a prompt for your AI agent to finish the rest. This page is the manual way, also for Serene projects.

> At the end of this page there is a prompt you can give your AI agent (Claude Code, GitHub Copilot, Cursor etc.) to do these steps for you.

## Before you start

- **Use git.** Commit or stash your changes, then create a branch for the upgrade, e.g. `git checkout -b upgrade-10.14.0`. Every step below can be reviewed with `git diff` and undone.
- **Find your current version.** It is the version of the `Serenity.*` packages in your `MyProject.Web.csproj`, e.g. `<PackageReference Include="Serenity.Net.Web" Version="10.6.3" />`. If you updated the packages without the template changes before, use the version you last applied the template changes for. `sergen.json` has the version the project was created with under `UpgradeInfo:InitialVersion`.
- **Read the release notes** after your version, up to the new one. Start with "Breaking Changes" and "Upgrading" sections of each.
- **StartSharp customers** need the serenity.is package source configured. See the [members dashboard](https://serenity.is/Dashboard) for the command.

## Step 1: Create the old and new template projects

Create two fresh projects: one from the template version your project is on, one from the new version. Give them **the same name as your project**, so namespaces match, and **the same features**.

```powershell
dotnet new install Serenity.Pro.Templates::10.6.3
dotnet new startsharp -n MyProject -o C:\Temp\template-old

dotnet new install Serenity.Pro.Templates::10.14.0
dotnet new startsharp -n MyProject -o C:\Temp\template-new
```

For Serene, use `Serene.Templates` and `dotnet new serene`.

The features are the switches of the template. `dotnet new startsharp --help` lists them, e.g. `--dashboards false` or `--meeting false`. Pass the same switches to both commands:

- Projects created from 10.14.0 or later list them in `sergen.json`, under `UpgradeInfo:Features`.
- For older projects, look at the package references: e.g. no `Serenity.Pro.Meeting` (before it was merged into `Serenity.Pro.Apps`) means `--meeting false`, no `Serenity.Demo.Northwind` means `--demo-modules false`.
- Serene has only one switch, `--DemoModules`.

A feature that is new in the target version, like Dashboards in 10.7.0, is not in your project yet. Leave it out of both (`--dashboards false`) unless you want to add it. To add a feature, turn it on only for the new project.

## Step 2: Apply the template changes with git

Put the two template projects into a temporary repository, as two commits:

```powershell
git init C:\Temp\template-changes
cd C:\Temp\template-changes

Copy-Item C:\Temp\template-old\MyProject.Web . -Recurse
git add -A
git commit -m "old template"
git tag template-old

git rm -r -q .
Copy-Item C:\Temp\template-new\MyProject.Web . -Recurse
git add -A
git commit -m "new template"
git tag template-new
```

The folder must be at the same path in this repository as in yours. If your repository has `MyProject.Web` in its root, as above, you're done. If your web project is somewhere else, e.g. `src/MyProject.Web`, copy it to `src\MyProject.Web` instead in both commits.

The second commit is now exactly what changed in the template. Bring it into your project with `git cherry-pick`, which merges it file by file into your code:

```powershell
cd C:\Path\To\Your\Repository
git fetch C:\Temp\template-changes "refs/tags/template-*:refs/tags/template-*"
git -c merge.conflictStyle=diff3 cherry-pick --no-commit template-new
```

Files you didn't change are updated, files the template added are added, and changes on both sides are merged. Where your changes and the template's touch the same lines, git leaves a conflict. `git status` lists them:

- **Both modified:** the file has `<<<<<<<` markers with your version, the old template version and the new one. Keep your intent and add the template's change to it. In `.csproj` and `package.json` files, take the template's new versions for the Serenity packages.
- **Deleted by us:** the template changed a file that you deleted. Keep it deleted with `git rm <file>`, unless you deleted it by mistake.
- **Generated files** (`Modules/ServerTypes/`, `Imports/`): take either version, e.g. `git checkout --theirs <file>`. The build creates them again.
- **`package-lock.json`:** take either version, `npm install` fixes it.

When there are no conflicts left, remove the temporary tags:

```powershell
git tag -d template-old template-new
```

## Step 3: Update the rest of the packages

The template changes update the packages that the template has. Check that every `Serenity.*` and `Serenity.Pro.*` package reference in your projects, including ones you added yourself, is at the new version, and that `.config/dotnet-tools.json` has the new `sergen` version.

## Step 4: Build and fix your own code

```powershell
npm install
dotnet build
```

If the first build warns that scripts can't resolve a `ServerTypes` file, build once more: the first build creates them.

Fix the build errors with the help of the release notes: their breaking changes say what replaces a removed or changed API. Then go through the breaking changes that don't cause a build error, e.g. a CSS class that was renamed or an option whose default changed, and search your code for them.

## Step 5: Test

Run the application against **a copy of your database** first: the new version's migrations run on the first start. Check sign in, a few grids and dialogs, and the pages the release notes mention. Run your tests, then commit.

## Using an AI agent

Give this prompt to your AI agent, after filling in the first lines. It does the steps above, and stops to ask you where a decision is yours.

````markdown
Upgrade this Serenity application to a new version, following
https://serenity.is/docs/migration/upgrading

- Web project: <path to MyProject.Web>
- Current version: <e.g. 10.6.3, or "find it">
- Target version: <e.g. 10.14.0>
- Template: <StartSharp or Serene>

How to work:
1. Check that git has no uncommitted changes, then create a branch named upgrade-<target version>.
   If there are uncommitted changes, stop and tell me.
2. Find the current version and the features the project has (sergen.json UpgradeInfo:Features,
   otherwise its package references). Tell me what you found before going on.
3. Read the release notes of every version after the current one up to the target, at
   https://serenity.is/docs/release-notes/<version>. List their breaking changes and upgrade
   steps for later.
4. Create the old and new template projects with the same name and features, outside the
   repository, and apply the template changes with git cherry-pick as the page describes.
   Don't turn on features the project doesn't have, unless I asked for them.
5. Resolve the conflicts. Keep my changes and add the template's change to them. Where both
   can't be kept, or a conflict changes behavior, ask me. Don't re-add files I deleted.
6. Make sure all Serenity packages and the sergen tool are at the target version, run
   npm install and dotnet build, and fix the build errors using the breaking changes in the
   release notes. Prefer the replacement the notes name over a workaround.
7. Search the code for the breaking changes that don't cause build errors (renamed CSS classes,
   changed defaults etc.) and fix them. When a fix changes behavior I may rely on, ask first.
8. Build again until there are no errors, run the tests if there are any, and don't commit.
9. Finish with a summary: what changed, what you left and why, questions for me, and what to
   check in the running application. Don't run it against my real database.
````
