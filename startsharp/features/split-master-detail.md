# Split Master Detail

Demonstrates how to implement a split view for master detail grids. Click on a customer row on top grid to view / modify its orders. 

Split.js library is used for panes.

![Split Master Detail](img/split-master-detail.png)

The panel is a page of its own, like the PageKit pages (`s-page-content`). Its head holds the title, a line under it with
how many records there are, and a `s-page-actions` with a switch between the list and the cards of the master grid, and
the add button of the grid, which the panel puts there with the `buttonElement` option of the grid instead of its toolbar
(see [Toolbar](../../grids/toolbar.md#placing-buttons-outside-the-toolbar)). The grid below the head is a card, as on a grid
page.

The master grid loads its records as they are scrolled (`InfiniteScrollView`) and shows them as rows or as cards
(`CardViewMixin`). A row or a card is a selection whose details are in the pane beside it: the arrow keys move it, Enter
opens the dialog of the record, and it stays selected when the rows are loaded again while the record is still there.
