# Unreleased

These notes collect the changes since 10.13.0 until the next release.

Two problems found right after 10.13.0 are fixed:

- **The attendees of a meeting.** Opening a meeting showed errors, and the type and status of its attendees were empty
  (StartSharp).
- **Server typings that changed from build to build.** A generated file could import a client type from a file that
  only re-exports it, and which file it picked could change with each build.

## The Attendees of a Meeting

Opening a meeting showed *The enum type "Meeting.MeetingAttendeeType" was not found* errors, and the Attendee Type and
Attendance Status columns of its attendee list were empty. Since 10.7.0 the keys of these enums are inferred from the
module, i.e. `Pro.Meeting.MeetingAttendeeType`, but the columns still named the old keys in their
`EnumSelectFormatter` attributes.

The columns set the formatter with the enum type now, so they follow the key of the enum:

```cs
[EnumSelectFormatter(typeof(MeetingAttendeeType), AllowClear = false)]
public MeetingAttendeeType AttendeeType { get; set; }
```

`EnumSelectFormatterAttribute` has this new constructor for an enum or a `StringEnum` type, like `EnumEditorAttribute`,
so the key does not have to be written by hand. The formatter also uses the text keys and texts that the members of the
enum declare, e.g. with a `DescriptionText` attribute, as the enum editor does, instead of always
`Enums.<EnumKey>.<Member>` (Serenity.Extensions).

### Upgrading

Updating the packages is enough. An application that has its own `EnumSelectFormatter` attributes with a hand-written
`EnumKey` may switch to the type constructor, which also avoids this kind of mismatch when an enum gets an inferred key.

## Server Typings That Changed From Build to Build

When one TypeScript file re-exports a type of another, e.g. a page that has
`export { CustomerCardView } from "./CustomerCardView"`, both files list that type. The type lister scanned the files in
parallel and kept the order in which they finished, and the generator took the first type it found for a registration
key. So a generated server typings file, e.g. the columns of a grid with a card view, could import the type from the
file that re-exports it, and that could change from one build to the next, leaving a modified file and, if the
re-export does not include that type, a broken build.

The type lister has a fixed order now:

- **By path, index files last.** The files are ordered by their path, and the index files (`index.ts`, `index.tsx`,
  `index.d.ts`...) come after the others, as they usually re-export the types of the others.
- **The declaring file first.** A type that a file declares comes before the same type that another file re-exports,
  so the generated code imports it from the file that declares it.

This applies to both `sergen` and the builds that generate the server typings (Pro.Coder).

### Upgrading

Updating the packages is enough. If a build of 10.13.0 or earlier changed the imports of a generated file in the
`ServerTypes` folder of an application, the next build should change them back.
