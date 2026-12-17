# Hover Cards

A hover card shows who or what is behind a name in a grid, without opening its dialog. Point at the customer of an order, and
a small card tells the contact, the city, and how much they ordered.

<video alt="A hover card of the customer of an order in the orders grid" controls preload="metadata" poster="img/hover-cards-poster.webp" data-scene="img/hover-cards.scene.json">
  <source src="img/hover-cards.mp4" type="video/mp4" />
</video>

The card opens when the pointer stays on the value, when the keyboard moves to its cell in a grid with cell navigation, or with a
long press on a touch screen.

## Writing a Card

A hover card is a class that derives from `HoverCard`. It loads its data, and tells what to show:

```ts
import { formatNumber } from "@serenity-is/corelib";
import { HoverCard, type HoverCardContent } from "@serenity-is/pro.extensions";
import { CustomerService, type CustomerSummaryResponse } from "../../ServerTypes/Northwind";
import { nsNorthwind } from "../../ServerTypes/Namespaces";

export class CustomerHoverCard extends HoverCard<{ idField?: string }, CustomerSummaryResponse> {
    static override[Symbol.typeInfo] = this.registerRecordView(nsNorthwind);

    protected override load(key: any) {
        return CustomerService.Summary({ CustomerID: key }, null, this.quietServiceOptions());
    }

    protected override getContent(data: CustomerSummaryResponse): HoverCardContent | null {
        if (!data?.CompanyName)
            return null;

        return {
            title: data.CompanyName,
            subtitle: [data.ContactName, data.City].filter(Boolean).join(" · "),
            stats: [
                { label: "Orders", value: formatNumber(data.OrderCount, "#,##0") },
                { label: "Revenue", value: formatNumber(data.Revenue, "#,##0.00") }
            ]
        };
    }
}
```

- `Summary` is an action that you write in your endpoint, and that returns only what the card shows. It should check the
  permission to see the customer, as any other service does.
- `quietServiceOptions()` makes a call that neither blocks the page nor shows an error, as the card is only a hint.
- The data of a record is kept for a while, so pointing at the same customer again doesn't call the service.
- Return `null` when there is nothing to show.

## Adding It to a Property

An attribute named `CustomerHoverCardAttribute` is generated for the class when you build the project. Add it to the property
in the columns class:

```cs
[EditLink, Width(240), CustomerHoverCard]
public string CustomerCompanyName { get; set; }
```

The server finds the ID of the customer from the join of the property, `CustomerID` here, and the grid loads that field even if it
has no column. Set it yourself when the property is not from a join: `[CustomerHoverCard(IdField = "CustomerID")]`.

Nothing else is needed, as `GridRecordViewsMixin` is enabled for all grids in `autoregister-init.ts`.

## What a Card Can Show

| Property of `HoverCardContent` | Description |
| --- | --- |
| `title` | The title, e.g. the name of the customer. |
| `subtitle` | The line under it. |
| `image` | The image of the avatar. Without one, the avatar has the initials of the title. |
| `initials` | The text of the avatar, in place of the initials of the title. |
| `colorKey` | What the color of the avatar comes from, e.g. the ID, so a record has the same color everywhere. |
| `status` | A status after the title, e.g. `{ text: "Away", kind: "warning" }`. |
| `stats` | The figures under the title, each with a `label` and a `value`. |
| `footer` | More content at the bottom. |

Override `render(data, ctx)` instead of `getContent` for a card with a layout of its own.

## Options of the Mixin

| Option | Default | Description |
| --- | --- | --- |
| `showDelay` | 450 | How long the pointer stays on a value before the card opens, in milliseconds. |
| `hideDelay` | 200 | How long the card stays after the pointer leaves it. |
| `longPressDelay` | 500 | How long a press takes to open it on a touch screen. |

## Record Views

A hover card is one kind of record view. The other one is the [card view](card-view-react.md), which shows the rows of a
grid as cards. [Record Views](../../framework/grid-columns.md#record-views) explains how they travel from the server to the grid.

The order, customer, employee, supplier and product cards of the Northwind samples are in the `NorthwindPro` folder of the
*Advanced Samples*.
