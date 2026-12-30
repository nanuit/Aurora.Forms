# Aurora.Forms

Controls and helpers for Windows Forms applications.

```
dotnet add package Aurora.Forms
```

Targets: .NET Framework 4.8, .NET 9 and .NET 10, Windows only. License: GPL-3.0-or-later.

## Contents

- [Overview](#overview)
- [User interface thread](#user-interface-thread)
- [Messages and forms](#messages-and-forms)
- [Lists and combo boxes](#lists-and-combo-boxes)
- [Text boxes with a pattern](#text-boxes-with-a-pattern)
- [Other controls](#other-controls)
- [Data grid](#data-grid)
- [Base classes for own controls](#base-classes-for-own-controls)
- [Known limitations](#known-limitations)

## Overview

| Namespace | Class | Purpose |
|---|---|---|
| `Aurora.Forms` | `ControlExtensions` | runs code in the user interface thread |
| | `Message`, `Misc` | message boxes, form of a control |
| | `ColumnSortListView` | list sorted by a click on a column header |
| | `EnumComboBox<T>` | combo box with the values of an enumeration |
| | `ComboStripItem` | combo box in a menu or status bar |
| `Aurora.Forms.NumericUpDown` | `Int32NumericUpDown`, `UInt32NumericUpDown` | input of integers |
| `Aurora.Forms.CustomControls` | `ColorChanger` | shows a color and lets the user change it |
| | `GroupBoxWithCheckBoxTitle` | group that can be switched on and off |
| | `Slider` | track bar with an input for the value |
| `Aurora.Forms.CustomControls.RegExpTextBox` | `RegExpTextBox`, `FormattedRegExpTextBox`, `EmailTextBox` | text boxes that check their content |
| `Aurora.Forms.CustomDataGrid` | `CustomDataGrid` | grid that changes several cells at once |
| | `DataGrid` | creates columns for any `DataGridView` |
| | `DataGridViewByteColumn`, `DataGridViewByteCell` | shows sizes in a unit |
| | `CustomDataGridComboBoxColumn`, `DataGridEnumComboBoxColumn<T>`, `ComboTypes` | columns with a combo box |
| | `ColumnDataDef`, `ColumnDataType`, `frmDataInput` | used by the context menu of the grid |
| `Aurora.Forms.CustomControls.GroupedComboBox` | `GroupedComboBox.GroupedComboBox` | combo box with entries in groups |
| | `BufferedPaint.BufferedPainter<TState>` | animated painting |
| | `DropDownControlBase.DropDownControlBase` | base class for own drop-down controls |

## User interface thread

```csharp
label.UIThread(() => label.Text = "done");              // waits until it has run
label.UIThreadBeginInvoke(() => label.Text = "done");   // does not wait
```

If the code is already in the right thread, both run it directly. `UIThread` does nothing if the control has been disposed.

## Messages and forms

```csharp
Aurora.Forms.Message.ShowMessage("Done.");
DialogResult answer = Aurora.Forms.Message.ShowMessage("Continue?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

Form owner = Aurora.Forms.Misc.GetParentForm(label);
```

Without a title "Program" is used. `GetParentForm` returns `null` if the control is not on a form. `Message` has the same name as `System.Windows.Forms.Message`, therefore the full name.

## Lists and combo boxes

`ColumnSortListView` sorts by the text of a column when its header is clicked, and changes the direction with every click. Numbers and dates are sorted as texts.

```csharp
EnumComboBox<DayOfWeek> days = new EnumComboBox<DayOfWeek> { ValueMember = "Index" };
days.SelectedValueChanged += (_, _) =>
{
    if (days.SelectedValue is int index)
        Console.WriteLine((DayOfWeek)index);
};
```

The entries are a `ComboTypes` table with the columns `Index` (number of the value) and `Text` (name). `EnumComboBox<T>.Enumerations` returns this table for other controls. Set `ValueMember` as above to get the number from `SelectedValue`.

`ComboStripItem` is available in the designer for menus and status bars. The combo box is in its property `Box`.

`GroupedComboBox` shows its entries sorted in groups. Namespace and class have the same name:

```csharp
using Aurora.Forms.CustomControls.GroupedComboBox.GroupedComboBox;
```

```csharp
GroupedComboBox cities = new GroupedComboBox
{
    DisplayMember = "Name",
    ValueMember = "Id",
    GroupMember = "Country",
    DataSource = table
};
```

## Text boxes with a pattern

```csharp
RegExpTextBox number = new RegExpTextBox
{
    RegExpPattern = @"^\d*$",
    InvalidBackColor = Color.MistyRose,
    ForceValidity = false
};
number.Match += (_, _) => Console.WriteLine("valid");
number.NoMatch += (_, _) => Console.WriteLine("invalid");
```

| Member | Purpose |
|---|---|
| `RegExpPattern`, `RegEx` | the pattern as text and as object |
| `IsValid` | result for the current text |
| `ForceValidity` | an invalid input is undone with a sound, and the focus cannot leave an invalid text |
| `InvalidForeColor`, `InvalidBackColor` | colors of an invalid text |
| `Match`, `NoMatch`, `InvalidRegExp` | events after each check |

With `ForceValidity` the pattern also has to match incomplete inputs, otherwise nothing can be typed. For example `^\d{4}$` never accepts the first digit, `^\d{0,4}$` does.

`EmailTextBox` has a pattern for email addresses. Leave `ForceValidity` off there, because an address is invalid while it is being typed.

`FormattedRegExpTextBox` moves with Tab and Shift+Tab between the groups of the pattern, for example the parts of a date in `^(\d+)\.(\d+)\.(\d+)$`. `AddFormatSection` only stores its values, they have no effect yet.

## Other controls

- `Int32NumericUpDown` and `UInt32NumericUpDown` have the value as an integer in `IntValue`. `Minimum` and `Maximum` are still 0 and 100 by default; a value outside throws an exception.
- `ColorChanger` shows its `Color`. A click opens the color dialog, `ColorChanged` reports a new selection by the user.
- `GroupBoxWithCheckBoxTitle` has a check box as title (`GroupTitle`). It enables and disables the group. Add the content to `GroupBox`, the state is in `TitleCheckBox.Checked`. At the beginning the box is not checked, but the group is enabled; set `TitleCheckBox.Checked = true` or `GroupBox.Enabled = false`.
- `Slider` combines a track bar and an input. `Value`, `Minimum`, `Maximum`, `TickFrequency`, `TickStyle`, `SmallChange`, `LargeChange` and `Orientation` are those of the track bar, `ShowValue` hides the input. `ValueChanged` reports changes. The range is 1 to 1000 by default.

## Data grid

`CustomDataGrid` is a `DataGridView` for a `DataTable`. Every column that is not read-only gets a context menu that sets a value in all selected cells of this column.

```csharp
public class FileGrid : CustomDataGrid
{
    protected override void SetColumns()
    {
        InsertGridViewColumn("Name", "File name", false);
        InsertNumericColumn("Size", "Size", false).ByteUnit = Bytes.GetUnit(Bytes.UnitFactor.Mega, Bytes.MathBase.Binary);
        InsertCheckBoxColumn("Active", "Active", false);
        InsertEnumComboBoxColumn<DayOfWeek>("Day", "Day", false);
    }
}
```

```csharp
FileGrid files = new FileGrid { AutoGenerateColumns = false };
files.FillGrid(table);

DataTable changes = files.GetChanges();      // null if nothing was changed
DataTable all = files.GetDatafromGrid();
```

`SetColumns` is called by `FillGrid` if there are no columns yet. The first parameter of the `Insert...Column` methods is the field of the table, the second one the header, the third one the read-only flag. All methods have an overload with the position of the column. `InsertComboBoxColumn` takes the entries from a table with the columns `Index` and `Text`, from any source with the names of its fields, or from an enumeration.

| To override | Called |
|---|---|
| `GetDataAsync`, `DataRetrieved` | by `LaunchDataRetrieval(argument)`: in the background, then in the user interface thread |
| `SaveDataAsync`, `DataSaved` | by `LaunchDataSaving(argument)`: the same for saving |
| `DataContentChanged`, `DataSelectionChanged` | when data or selection change, after `SetStatusInfo()` was called once |
| `AddColumnContextMenu`, `HandleContextMenuAction`, `ContextMenuWorker_RunWorkerCompleted` | for own entries in the context menu |

The background work uses the `BackgroundWorker` fields `GetDataWorker`, `SaveDataWorker` and `ContextMenuWorker`. For derived classes there are also `RemoveColumnByName`, `SetColumnReadOnly` and `SetSelectedColumnsValue`.

The static class `DataGrid` creates the same columns for any `DataGridView`: `CreateGridViewColumn`, `CreateNumericColumn`, `CreateCheckBoxColumn`, `CreateComboBoxColumn` and `CreateEnumComboBoxColumn`. `DataGrid.GetSelectedRowsFromCells(grid)` returns the rows of all selected cells.

The values of a `DataGridViewByteColumn` have to be of the type `long`. The unit is set with `ByteUnit`, see [Aurora.Math](https://github.com/nanuit/Aurora.Math).

## Base classes for own controls

These classes are in the namespaces `BufferedPaint` and `DropDownControlBase` below `Aurora.Forms.CustomControls.GroupedComboBox`.

- `BufferedPainter<TState>` paints a control with animated transitions between states (Buffered Paint API of Windows). Paint in the event `PaintVisualState`, describe transitions with `AddTransition(from, to, milliseconds)` and automatic changes with `AddTrigger(type, state)`. The types are `Hot`, `Pushed` and `Focused` (`VisualStateTriggerTypes`). `State`, `DefaultState`, `DefaultDuration`, `Enabled` and `BufferedPaintSupported` control it; the entries are in `Transitions` (`BufferedPaintTransition<TState>`) and `Triggers` (`VisualStateTrigger<TState>`). The event has `BufferedPaintEventArgs<TState>` with `State` and `Graphics`. The control must not use `OptimizedDoubleBuffer`.
- `DropDownControlBase` looks like a combo box and leaves the content of the drop-down to the derived class. Its events are `DropDown`, `DropDownClosed` and `PaintContent` (`DropDownPaintEventArgs` with `Bounds` and `DrawFocusRectangle`), derived classes also get `DropDownButtonClick`. `DroppedDown` opens and closes it, `DrawWithVisualStyles` selects the appearance.

## Known limitations

- `EmailTextBox` accepts letters, digits, `.`, `-` and before the `@` also `_`. Rarer addresses, for example with `+`, are invalid.
- `DataGridViewByteColumn.ByteUnit` can only be set after the column was added to a grid, before that it throws an exception.
- `ColumnSortListView.SortColumn` has no effect.
- `FormattedRegExpTextBox` throws an exception if Tab is pressed before the text has matched the pattern once.
- The input window of the grid is opened from a background thread. An invalid number shows a German error text.
