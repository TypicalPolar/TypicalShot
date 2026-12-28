[Components]
Name: "plugins\box"; Description: {cm:box}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Box\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Box; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.Box\Languages\greenshot.box.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Box"; String: "1"; Components: not plugins\box

[CustomMessages]
box=Box plug-in
en.box=Box plug-in
it.box=Plugin Box
ptBR.box=Plug-in do Box
tr.box=Box eklentisi
