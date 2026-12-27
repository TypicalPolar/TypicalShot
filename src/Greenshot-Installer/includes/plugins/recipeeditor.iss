[Components]
Name: "plugins\recipeeditor"; Description: {cm:recipeeditor}; Types: default full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.RecipeEditor\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.RecipeEditor; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.RecipeEditor\Languages\greenshot.recipeeditor.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "RecipeEditor"; String: "1"; Components: not plugins\recipeeditor

[CustomMessages]
recipeeditor=Recipe Editor plug-in
en.recipeeditor=Recipe Editor plug-in
de.recipeeditor=Rezept-Editor Plug-in
ptBR.recipeeditor=Plug-in do Recipe Editor
