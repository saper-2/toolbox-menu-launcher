Toolbox Menu Launcher
---
Program creates a menu with programs items that can be launched.

Clicking item with Ctrl result displaying item info.
Clicking item with Shift force item into elevated privileged mode.

Displayed menu structure is in file MenuConfig.xml.
The file have following basic content (this is a XML file):
```
<?xml version="1.0" encoding="utf-8"?>
<menu iconsize="24">
	<item  attrib="Val" >....</item>
</menu>
```
Each item in menu is defined by tag "item".

Item can have a attribute ```submenu="1"``` then all items defined inside this tag will be placed as submenu of this item.
Submenu item tag require those attributes:
```submenu="1"```
```text="SUB-MENU Title"```
Optional:
```ico="relative_path\..\from\toolbox_exe_file\to_png_icon.png"```

A item tag consists  from attributes and tag content (value), e.g.:
```<item relative="1" path="..\path\to\the\exe_or_script">VALUE: This will be displayed name in ToolboxLauncherMenu</item>```
Required attributes are:
```relative="0|1"``` - 0=absolute path (e.g.: "c:\program files\program\exe.exe") , 1=relative towards the ToolboxLauncherMenu.exe (like in e.g. above)
```path="path\to\..\the_program.exe"``` - path to the program/script
Optional attributes are:
```ico="..\relative\path\to_the_icon.png"``` - path to the program icon
```elevated="1"``` - run program with elevated privileges (as Admin)
```params="a b c d e"``` - parameters for the program
```cwd="xxx"``` - set working directory for application. Default: path is set to item program exe file location
```task="task"``` - pin this item as task with to jump list, can have any value(matters attribute name `task`)

Jump List (Windows 7+)
---
Right-click on the pinned ToolboxMenu taskbar button shows:
* **Recent** - recently launched items (most recent on top). Items can be removed from the list via Jump List context menu.
* **Tasks** - items marked with `task` attribute (in config order).

Jump List items run `ToolboxMenu.exe --run KEY`, so `elevated`, `params`, `cwd` and `relative` work the same as from the menu
(holding Shift while clicking forces elevated mode). KEY is a hash of path/params/cwd/relative/elevated, so changing the
displayed name or moving item to another submenu keeps it in Recent. Ctrl+click on menu item shows its key.

Optional attributes of the root `<menu>` tag:
```recent="10"``` - number of items in Recent (default 10, `0` disables Recent)
```recenttitle="Recent"``` - title of the Recent category

Recent list is stored in `MenuRecent.xml` next to the exe.
Jump List icons must be `.ico`/`.exe`/`.dll` - for `ico` pointing to `.png` the program exe icon is used.

Example:
```
<menu iconsize="24" recent="8" recenttitle="Ostatnio uruchamiane">
	<item path="C:\Windows\System32\cmd.exe" relative="0" task="1">Command prompt</item>
	<item path="tools\procexp.exe" relative="1" elevated="1" task="1">Process Explorer</item>
</menu>
```

