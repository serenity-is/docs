# Upgrading with Stargen

Stargen upgrades a StartSharp project to a new Serenity version. It merges the changes of the template into your project, updates the packages, and fixes or reports the places in your own code that a breaking change touches. You choose what to apply on a screen in your browser, and finish the rest by hand or with an AI agent.

It is a .NET tool for StartSharp customers. It can also [turn a Serene project into a StartSharp one](#from-serene-to-startsharp). To upgrade without it, see [Upgrading Your Project](upgrading.md).

> Stargen 10.14 and later works differently from the older versions, which ran search and replace scripts for each release. If you used it before, update it and read this page again.

## Quick Start

1. Commit your changes, and create a branch, e.g. `git checkout -b upgrade-10.25.0`.
2. Install or update the tool:

   ```powershell
   dotnet tool update -g stargen
   ```

3. Run it in the folder of your web project, the one with `sergen.json`, with the version you want:

   ```powershell
   stargen --to 10.25.0
   ```

4. Look through the options in the browser, and click **Upgrade**.
5. Give `obj/upgrade/PROMPT.md` to your AI agent, or follow `obj/upgrade/report.md` yourself, see [Finishing the Upgrade](#finishing-the-upgrade).
6. Run the application with a copy of your database, test it, and commit.

## Before You Start

- **Use git.** Stargen needs it, and doesn't start the upgrade while the project has uncommitted changes. That way `git diff` shows exactly what it did, and you can undo it.
- **The package source.** Stargen and the templates come from the serenity.is package source. If you don't have it yet, the [members dashboard](https://serenity.is/Dashboard) has the command for it. We recommend [mapping our packages to it](#mapping-our-packages-to-our-source), so that they never come from another source.
- **The .NET SDK.** Stargen needs the .NET 10 SDK, also when your project is on an older .NET version.
- **Close the application** and stop any `dotnet watch`, so that files are not locked.

Use the version of stargen that is the same as the version you upgrade to, or newer. An older one doesn't know the steps of the new release.

### Mapping Our Packages to Our Source

When a package is on more than one source, .NET takes the highest version, whatever the source. With a [package source mapping](https://learn.microsoft.com/en-us/nuget/consume-packages/package-source-mapping), you tell NuGet where each package may come from. Add this to the `NuGet.Config` of your user, which is `%AppData%\NuGet\NuGet.Config` on Windows and `~/.nuget/NuGet/NuGet.Config` on Linux and macOS, inside `<configuration>`:

```xml
<packageSourceMapping>
  <packageSource key="nuget.org">
    <package pattern="*" />
  </packageSource>
  <packageSource key="serenity.is">
    <package pattern="Serenity.Pro.*" />
    <package pattern="Serenity.Demo.AdvancedSamples" />
    <package pattern="stargen" />
  </packageSource>
</packageSourceMapping>
```

The keys are the names of your sources, which `dotnet nuget list source` shows. If you have other sources, e.g. one of your company, add them with their packages too, as NuGet doesn't look at a source that isn't in the mapping.

## How It Works

Your project started as a copy of the template. Stargen creates two fresh projects with your project's name and features, one from the template version you are on and one from the new version. It then compares three versions of each file:

| The file in your project | What stargen does |
| --- | --- |
| You didn't change it | Updates it to the new template's version. |
| You changed it, the template didn't | Leaves it as it is. |
| Both changed it, in different places | Merges the two. |
| Both changed the same lines | It is a [conflict](#files-with-conflicts). You choose what happens. |
| You deleted it | Doesn't bring it back. The report lists it, in case you moved it. |
| It is new in the template | Adds it. |

JSON files without comments, e.g. `appsettings.json` and `package.json`, are merged by their settings instead of their lines, and the Serenity packages in the project file are set to the new version. This includes projects with central package management (`Directory.Packages.props`). Generated files, like `ServerTypes`, are recreated by your build.

Stargen changes only files. It doesn't touch your database and doesn't commit anything. The migrations that the new version adds run when you start the application.

### The Starting Version

Many projects update the packages without the template changes, so the version of the packages alone doesn't tell where a project is. Stargen looks at the last upgrade it applied, the version the project was created with, and the version of the packages. It takes the one whose template is closest to your files, and shows it at the top of the screen. If it is wrong, pass it yourself:

```powershell
stargen --from 10.6.3 --to 10.25.0
```

Single files may be older than the rest, e.g. when you skipped some of the changes in an earlier upgrade. Stargen compares each such file with the older template version that matches it best, so you don't have to upgrade version by version.

After the upgrade, `sergen.json` has the new version under `UpgradeInfo:AppliedVersion`, and the modules of your project under `UpgradeInfo:Features`. Commit them, as the next upgrade starts from there.

## The Options

`stargen --to <version>` opens this screen. The first run takes a few minutes, as it downloads the templates. Nothing changes in your project until you click **Upgrade**, so you can close it with `Ctrl+C` in the terminal.

![The options screen, with the features of the project and the Upgrade button](img/stargen-options.png)

The defaults are right for most projects. These are the parts, from top to bottom.

### Features

The modules of the template, e.g. Meeting or Dashboards.

- **in your project**: it is upgraded. You can't turn it off here. To remove a module, do it before or after the upgrade.
- **not in your project** and **new since** your version: it is off, and you get none of its changes. Turn it on to add the module with its files, package, settings and startup code.
- **not available**: your edition doesn't include its package.

### Upgrade Steps

The changes that the release notes describe, with the version they came in, e.g. "Grid query bar" or "Invitations". Each says what it changes in your application, and can have a choice of its own, e.g. the default theme. A **required** one can't be turned off, as other changes need it.

A step that is off when the screen opens would change how your application behaves, so it is for you to decide, e.g. logging the changes of all the entities.

Turn off a step if you don't want that change. Keep in mind that later upgrades don't offer it again. You can still add it by the release notes of its version.

### Other Template Changes

Everything else that changed in the template, by folder. Leave these on unless you know that a part doesn't apply to you. The steps above and the new packages often rely on them.

### Files with Conflicts

The files where you and the template changed the same lines. Click **Show conflicts** to see each place with your lines, the old template's and the new template's:

![A conflict in Startup.cs, with your lines, the old template and the new template side by side](img/stargen-conflicts.png)

Choose what to do with each file, or use **Set all to…** for all of them:

| Choice | What you get | Use it when |
| --- | --- | --- |
| **Template's code, yours as comments** (default) | The new template's code is active, and your lines are in an `UPGRADE yours:` comment above it. | You want the project to build first, and put your changes back one by one. It also suits AI agents. |
| **Merge, leave markers** | The `<<<<<<<` markers of git, with both sides. The project doesn't build until you resolve them. | You resolve conflicts in an editor or a merge tool. |
| **Take the template's version** | The whole file of the new template. Your changes in it are dropped. | You never really customized the file, e.g. it was only reformatted. |
| **Keep yours** | Your whole file, without the template's changes. | You replaced the file with your own, and the template's changes don't matter to you. |

In project and config files, e.g. `.csproj` or `appsettings.json`, the first choice is called **Your lines, template's as comments**. There your lines stay active, as your packages and settings are needed to build, and the template's are in an `UPGRADE template` comment. File types that can't have such comments, e.g. `.tsx` and `package.json`, only have the other three, and leave markers by default.

Only the places that overlap are in question with the first two. The rest of the file is merged in either case.

### Your Own Code

Places in code you wrote that a breaking change touches:

- **Fixes** are changes that stargen can make safely. Turn one off to only have its places listed in the report.
- **To check by hand** are places that need a decision. They are only listed in the report, with what to do.

### The Result

The bar at the bottom counts what happens to the files, and each step lists its own. The words there and in the report mean:

| Word | Meaning |
| --- | --- |
| update, new file, delete | Your copy was as the template had it, so it follows the new template. |
| merge | Your changes and the template's are both in the file. |
| merge, review | The same, but in one place your value was kept where the template changed it. |
| kept yours, review | Your version was kept where the template expected something else. |
| yours as comments, conflict, template's version, kept yours | A file with conflicts, by your choice for it. |
| not in your project | The template changed a file that you deleted or moved. |
| already applied | Your file already has the change. |
| left to the build | A generated file, which the build creates. |

## Finishing the Upgrade

Stargen writes these to `obj/upgrade` in your project:

- **`report.md`**: what it did to each file, and the list under "What is left to do". The places in your own code are there with their lines.
- **`PROMPT.md`**: the instructions for an AI agent to do what is left.

The `obj` folder is usually not in git, so copy the report elsewhere if you want to keep it.

Commit the result before you go on, e.g. as "apply template changes". The fixes that follow are then easy to review on their own.

### With an AI Agent

Open your agent (Claude Code, GitHub Copilot, Cursor etc.) in the folder of your repository, and ask for this:

```text
Read obj/upgrade/PROMPT.md in the web project, and follow it.
```

The prompt is written for your upgrade. It tells the agent which files have conflicts, which places to check, and how to build. It also lists what you decided, e.g. the modules and steps you left out, so that the agent doesn't add them or undo the merge. It ends with a summary for you, and the agent doesn't commit.

Some advice from the upgrades we did this way:

- Let the agent read the [release notes](https://serenity.is/docs/release-notes), or keep its access to the web on. They tell what replaces a removed API.
- Answer its questions about your own code, e.g. whether a customization is still needed. Those are the decisions it can't make well.
- Read its summary for what it left, and review its changes with `git diff`. Look closely at the places where it dropped a piece of your code.
- If it wants to bring back old template code to fix a build error, ask for the replacement in the release notes first.

### By Hand

1. **Conflicts.** Search the project for `UPGRADE`, and for `<<<<<<<` if you chose markers. A conflict kept as a comment looks like this:

   ```cs
   #warning UPGRADE: your code before the upgrade is in the comment below, the new template's code is active
           // UPGRADE yours:
           // if (Configuration.GetValue<bool>("UseForwardedHeaders"))
           // {
           //     services.Configure<ForwardedHeadersOptions>(options => options.ForwardedHeaders =
           //         ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost);
           // }
           // UPGRADE end
           services.AddForwardedHeadersSettings();
   ```

   Find what *you* had changed in the commented code, here the `XForwardedHost` flag. Put that into the new code if you still need it, and delete the comment with its `#warning`. If you changed nothing that matters, only delete the comment. The `#warning` makes the build list the places left in C# files.

2. **To review.** Look at the files under this heading in the report. Your value was kept in them, so check that it is still what you want.
3. **Build.**

   ```powershell
   npm install
   dotnet build
   ```

   With pnpm, use `pnpm install`. If the first build warns that scripts can't resolve a `ServerTypes` file, build once more: the first build creates them.

4. **Build errors.** They are mostly in your own code, where an API changed. The "Breaking Changes" and "Upgrading" sections of the [release notes](https://serenity.is/docs/release-notes), for each version you passed, tell what replaces it.
5. **Your own code: to check by hand.** Go through the places under this heading. Each says what changed. Some need no change.
6. **Run the rules again.** Some places can only be found after the build creates the generated files:

   ```powershell
   stargen rules
   ```

   It remembers your last upgrade and its options, and writes `obj/upgrade/rules-report.md`.

### Test and Commit

Run the application with **a copy of your database** first, as the migrations of the new version run on the first start. Check these at least:

- signing in and out, also the sign-in page itself, as settings added by an upgrade can hide forms and texts from anonymous users,
- a few of your own grids and dialogs, with saving a record,
- the users and roles pages, and the permissions of a user who is not an administrator,
- the pages whose files had conflicts.

Then run your tests, and commit.

## Changing Your Mind

You can undo the upgrade and run it again with other options. These two commands, in the root of your repository, delete **all** the uncommitted changes and new files, so run them only if you have nothing else to lose there:

```powershell
git reset --hard
git clean -fd
```

If you committed the result already, reset to the commit before it instead, e.g. `git reset --hard HEAD~1`.

This is also the way to add a module or a step that you left out. Stargen doesn't upgrade a project again to the version it is at, and a second run over a finished upgrade would show the conflicts you resolved once more. After you go on working, add a step by its release notes instead. A module you left out can be turned on in the next upgrade.

## From Serene to StartSharp

With `--to-template`, stargen merges the differences between the two templates into a Serene project:

```powershell
stargen --to-template startsharp
```

The project stays at its version, unless you also pass `--to`. Upgrading first and switching after keeps the two kinds of changes apart. The screen lists the modules of StartSharp, where you pick the ones you want. Everything else works as described above. See also [Serene to StartSharp](serene-to-startsharp.md).

## Without the Screen

For a script, or to keep the choices in a file:

```powershell
stargen plan --to 10.25.0
```

This prints what would happen, and writes `obj/upgrade/plan.json` without changing the project. Edit `enabled` of the steps, `value` of the features and options, and `choice` of the conflicts (`comments`, `markers`, `template` or `yours`), then apply it:

```powershell
stargen apply --to 10.25.0 --plan obj/upgrade/plan.json
```

Without `--plan`, it applies the defaults. The exit code is 2 when there are conflict markers to resolve, and 1 for an error.

| Option | Description |
| --- | --- |
| `-p`, `--project <dir>` | The folder of the web project, the current one by default. |
| `--to <version>` | The version to upgrade to. |
| `--to-template startsharp` | Turns a Serene project into a StartSharp one. |
| `--from <version>` | The version the project is at, if the detected one is wrong. |
| `--plan <file>` | The plan to apply, only for `apply`. |
| `--notes <dir>` | A folder with the release notes as `.md` files, to add their breaking changes to the report. |
| `--no-older-bases` | Compares the files only with the version the project is at, not also with older ones. |
| `--force` | Upgrades although there are uncommitted changes. |
| `--no-browser`, `--port <port>` | Prints the address of the screen instead of opening it, and sets its port. |

## Limits and Problems

- **It upgrades only the web project.** Update the packages of your other projects, e.g. a test project, yourself, unless their versions are in a shared `Directory.Packages.props`.
- **Very old projects.** The templates are available from version 6.0. An older project is compared with the closest template there is, so more of it looks like your own changes, and more is left to do by hand. For those, see [Upgrades up to 6.1](#upgrades-up-to-61) first.
- **A version can't be found right after a release.** NuGet caches the list of versions for half an hour. Wait, or run `dotnet nuget locals http-cache --clear`.
- **A merged file doesn't look right.** The report tells which files had lines from both sides at the same place. The order can matter there, e.g. for the middleware in `Startup.cs`.
- **Disk space.** The downloaded templates are kept in `.serenity/upgrade-cache` in your user folder, for the next upgrade. You can delete it when you are done.

## Upgrades up to 6.1

The older guides in this section, from Serenity 3.14 to 6.1.6, say that stargen automates their changes. That is the old stargen, which is still available as version 6.8.1.2:

```powershell
dotnet tool uninstall -g stargen
dotnet tool install -g stargen --version 6.8.1.2
stargen upgrade
```

It searches and replaces text in your code, so commit before you run it, and check what it changed. When the project is at 6.1 and builds, go back to the current version with `dotnet tool update -g stargen`, and upgrade to the latest release as this page describes.
