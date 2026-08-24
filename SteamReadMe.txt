[h1]Quasimorph Simple Data Loader[/h1]


A simple utility which can export all of the game's data as well as import data changes.

While this mod does export the localization data, it does not support changing it.

The process is:
[list]
[*]Run the game with the mod installed.
[*]The mod will copy the data to the Export Folder found at [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_SimpleDataLoader\Export[/i].
[*]Copy files that need to be changed to the Import folder at [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_SimpleDataLoader\Import[/i]
[*]Edit the files in the Import folder as needed.
[*]Run the game to see the changes.
[/list]

[h1]Warning[/h1]

[h2]Data[/h2]

When a new version of the game is released, any files that were copied to the import directory should be deleted and the desired edits should again be made from copies from the Export folder.
Otherwise the game may crash or cause game corruption.

The formatting is very important. Note that some editors like Visual Studio Code will write out four spaces instead of a tab when pressing the tab key.  This will break the import.

[h2]Other Mods vs Data Load[/h2]

Due to how the game loads data, if there are two or more mods that are changing data, the last mod that loaded the data wins.
The mod load order can be changed using the gear icon on the upper right of the main menu.  Try moving this mod lower in the list.

[h1]Usage[/h1]

The remainder of this document contains detailed information of the mod's usage.

When the game is run, the game's config_* files will be exported to the [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_SimpleDataLoader\Export[/i] folder.
This data will be replaced on every game run.

If the data has changed, a warning will be added to the game's Player log, indicating which file has been overwritten.

To backup old copies of the data on change, see the ArchiveData option in the configuration section.

[h3]Data Overview[/h3]

The files often contain more than one table, with each table starting with a [i]#<table name>[/i]

The item ids generally do not match the name displayed in the game, so the user will need to find the actual item ids.  An easy way to find an item's id is to search for the text in the localization.tsv.  A part of the localization key should be the item's ID.

For example, Raptor has the id of [i]anc_shotgun_1[/i].
[i]item.anc_shotgun_1.name	Raptor[/i]

The debug's console command [i]itemscan[/i] allows the user to mouse over an item to get the id, and the [i]allitems[/i] command will spawn one of everything the the ship's cargo.

[b]WARNING:[/b] Using any console command will disable achievements for that save.

[h2]Change Data[/h2]

To modify the data, make a change to a file or files in the Export folder and copy them to the Import folder found at [i]%AppData%\..\LocalLow\Magnum Scriptum Ltd\Quasimorph_ModConfigs\QM_SimpleDataLoader\Import[/i]

When the game is run, the changes will be imported.

When importing data to the game, it may not be safe to remove the mod without losing the save.  It depends on what is changed.

[h3]Important Notes[/h3]

The file formats must be exactly as they are exported. The values can be modified, but any spaces, tabs, new lines, etc. must be identical in format.

Note that some editors such as Visual Studio Code will convert the tab key to spaces instead of a tab.  The game requires tabs to delineate columns and must not be spaces.

[h1]Configuration[/h1]

The configuration file will be created on the first game run and can be found at [i]config.json[/i].
[table]
[tr]
[td]Name
[/td]
[td]Default
[/td]
[td]Description
[/td]
[/tr]
[tr]
[td]DumpData
[/td]
[td]true
[/td]
[td]If true, exports the [i]config_*[/i] files to the export directory
[/td]
[/tr]
[tr]
[td]ArchiveData
[/td]
[td]false
[/td]
[td]If true, will create a backup of files that have changed in an Archive sub folder
[/td]
[/tr]
[/table]

[h1]Support[/h1]

If you enjoy my mods and want to buy me a coffee, check out my [url=https://ko-fi.com/nbkredspy71915]Ko-Fi[/url] page.
Thanks!

[h1]Source Code[/h1]

Source code is available on GitHub at https://github.com/NBKRedSpy/QM-SimpleDataLoader

[h1]Change Log[/h1]

See CHANGELOG.md at https://github.com/NBKRedSpy/QM-SimpleDataLoader
