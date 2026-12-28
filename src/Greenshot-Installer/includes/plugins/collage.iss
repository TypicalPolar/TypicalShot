[Components]
Name: "plugins\collage"; Description: {cm:collage}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Collage\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Collage; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.Collage\Languages\greenshot.collage.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[Registry]
; The collage files open in the collage window, like the other files of Greenshot through {#FileOpener} --file (the plugin takes them
; before the recipes): .gscz is a collage with its images (a zip), .gsct a collage template (JSON, without images)
Root: HKA; Subkey: Software\Classes\.gscz\OpenWithProgids; ValueType: string; ValueName: "TypicalShot.Collage"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.Collage; ValueType: string; ValueName: ""; ValueData: "{cm:collagefile}"; Flags: uninsdeletekey noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.Collage\DefaultIcon; ValueType: string; ValueName: ""; ValueData: """{app}\TypicalShot.exe"",0"; Flags: noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.Collage\shell\open\command; ValueType: string; ValueName: ""; ValueData: """{app}\{#FileOpener}"" --file ""%1"""; Flags: noerror
Root: HKA; Subkey: Software\Classes\.gsct\OpenWithProgids; ValueType: string; ValueName: "TypicalShot.CollageTemplate"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.CollageTemplate; ValueType: string; ValueName: ""; ValueData: "{cm:collagetemplatefile}"; Flags: uninsdeletekey noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.CollageTemplate\DefaultIcon; ValueType: string; ValueName: ""; ValueData: """{app}\TypicalShot.exe"",0"; Flags: noerror
Root: HKA; Subkey: Software\Classes\TypicalShot.CollageTemplate\shell\open\command; ValueType: string; ValueName: ""; ValueData: """{app}\{#FileOpener}"" --file ""%1"""; Flags: noerror

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Collage"; String: "1"; Components: not plugins\collage

[CustomMessages]
collage=Collage plug-in (beta)
en.collage=Collage plug-in (beta)
collagefile=TypicalShot collage
en.collagefile=TypicalShot collage
de.collagefile=TypicalShot-Collage
collagetemplatefile=TypicalShot collage template
en.collagetemplatefile=TypicalShot collage template
de.collagetemplatefile=TypicalShot-Collage-Vorlage
