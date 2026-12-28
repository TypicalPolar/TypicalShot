[Components]
Name: "plugins\print"; Description: {cm:print}; Types: default full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Print\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Print; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Print"; String: "1"; Components: not plugins\print

[CustomMessages]
print=Printing plug-in
en.print=Printing plug-in
de.print=Druck-Plug-in
