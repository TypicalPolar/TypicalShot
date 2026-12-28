[Components]
Name: "plugins\t3code"; Description: {cm:t3code}; Types: default full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.T3Code\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.T3Code; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.T3Code\Languages\greenshot.t3code.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "T3Code"; String: "1"; Components: not plugins\t3code

[CustomMessages]
t3code=T3 Code plug-in
en.t3code=T3 Code plug-in
de.t3code=T3-Code-Plug-in
