# Toolbox Menu Launcher

A small launcher that shows a menu of your tools and programs, grouped into submenus. Pin it to the taskbar and
all your tools are one click away.

![Toolbox Menu with nested submenus](screenshots/toolbox-menu-screenshot.png)

- **Click** an item to launch it.
- **Ctrl+click** an item to show its details (paths, parameters, working directory, etc.).
- **Shift+click** an item to run it with elevated privileges (as Administrator).

## Configuration

The menu structure is defined in the `MenuConfig.xml` file, located next to `ToolboxMenu.exe`.
Basic structure of the file:

```xml
<?xml version="1.0" encoding="utf-8"?>
<menu iconsize="24">
	<item attribute="value">Displayed name</item>
</menu>
```

Each menu entry is an `<item>` tag. Optional attributes of the root `<menu>` tag:

- `iconsize="24"` - size of the menu icons in pixels (default 24)
- `recent="10"` - number of items in the Jump List *Recent* category (default 10, `0` disables it)
- `recenttitle="Recent"` - title of the Jump List *Recent* category

### Submenus

An item with the `submenu="1"` attribute is a submenu - all items placed inside it are shown in that submenu.
Submenus can be nested.

Required attributes:

- `submenu="1"`
- `text="Submenu title"` - displayed name of the submenu

Optional attributes:

- `ico="icons\submenu.png"` - path to the submenu icon, relative to `ToolboxMenu.exe`

### Program items

A program item consists of attributes and a value - the name displayed in the menu, e.g.:

```xml
<item relative="1" path="..\path\to\the\program.exe">Displayed name</item>
```

Required attributes:

- `path="path\to\the_program.exe"` - path to the program or script

Optional attributes:

- `relative="0|1"` - `0` = absolute path (e.g. `C:\Program Files\Program\program.exe`), `1` = path relative to
  `ToolboxMenu.exe` (as in the example above); default `0`
- `ico="icons\program.png"` - path to the item icon; by default the icon is taken from the program itself
- `noico="1"` - don't show any icon for this item (neither from `ico` nor from the program); the value doesn't matter,
  only the presence of the attribute
- `elevated="1"` - always run the program with elevated privileges (as Administrator)
- `params="a b c"` - command line parameters for the program
- `cwd="D:\some\folder"` - working directory of the program; by default it's the folder of the program
- `task="1"` - pin the item to the *Tasks* category of the Jump List; the value doesn't matter, only the presence of the
  attribute

### Separators

An item with `-` as its value is shown as a separator line:

```xml
<item path="">-</item>
```

## Jump List (Windows 7+)

Right-clicking the pinned ToolboxMenu taskbar button shows:

- **Recent** - recently launched items, the most recent on top. Items can be removed using the Jump List context menu.
- **Tasks** - items marked with the `task` attribute, in the order of the config file.

![Jump List with Recent and Tasks](screenshots/toolbox-menu-screenshot2.png)

Jump List items run `ToolboxMenu.exe --run KEY`, so `elevated`, `params`, `cwd` and `relative` work the same way as
in the menu (holding Shift while clicking also forces elevated mode).
`KEY` is a hash of `path`, `params`, `cwd`, `relative` and `elevated` - renaming an item or moving it to another
submenu keeps it in *Recent*. Ctrl+click on a menu item shows its key.

Notes:

- The *Recent* list is stored in `MenuRecent.xml` next to `ToolboxMenu.exe`.
- Jump List icons must be `.ico`, `.exe` or `.dll` files. If `ico` points to a `.png` file, the icon of the program
  itself is used instead.

Example:

```xml
<menu iconsize="24" recent="8" recenttitle="Recently launched">
	<item path="C:\Windows\System32\cmd.exe" relative="0" task="1">Command prompt</item>
	<item path="tools\procexp.exe" relative="1" elevated="1" task="1">Process Explorer</item>
</menu>
```

## Example `MenuConfig.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<menu iconsize="24" recent="10" recenttitle="Recent">
	<item relative="1" path="..\Tools\FileZilla\filezilla.exe" task="1">FileZilla FTP</item>
	<item submenu="1" text="Hash and String tools" ico="icons\hash.png">
		<item relative="1" path="..\Tools\StringHaszers.exe">MD5/SHA1/SHA512/Base64</item>
	</item>
	<item relative="1" path="">-</item>
	<item submenu="1" text="DBs" ico="icons\database.png">
		<item path="..\DB-Tools\FlameRobin-0.9.3.2077-x64\flamerobin.exe" relative="1">FlameRobin (Firebird)</item>
		<item path="..\DB-Tools\DBeaver\dbeaver\dbeaver.exe" relative="1">DBeaver Universal DB Manager</item>
		<item submenu="1" text="PostgreSQL" ico="..\DB-Tools\pgAdmin\v4-1.6\pgAdmin4.png">
			<item path="..\DB-Tools\pgAdmin\v3-1.22\pgadmin3.exe" relative="1">pgAdmin 3</item>
			<item path="..\DB-Tools\pgAdmin\v4-4.14\runtime\pgAdmin4.exe" relative="1">pgAdmin 4</item>
		</item>
	</item>
	<item submenu="1" text="Other" ico="icons\other.png">
		<item submenu="1" text="Tools">
			<item relative="0" path="D:\Tools\SysTools\SysinternalsSuite\procexp64.exe" elevated="1" task="1">Process Explorer</item>
		</item>
		<item relative="1" path="..\Tools\augenmass-master\augenmass.html">Augenmass HTML</item>
		<item relative="1" path="..\Tools\HxD-HexEditor\HxD.exe">HxD Hex Editor</item>
		<item relative="0" path="D:\Programs\OBS-Studio\bin\64bit\obs64.exe">OBS Studio (x64)</item>
		<item relative="0" path="D:\Programs\Shotcut\shotcut.exe">Shotcut</item>
	</item>
</menu>
```

## License

MIT - see [LICENSE](LICENSE).

---
# EOF
