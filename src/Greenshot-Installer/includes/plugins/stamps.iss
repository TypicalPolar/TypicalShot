[Components]
Name: "plugins\stamps"; Description: {cm:stamps}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Stamps\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Stamps; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.Stamps\Languages\greenshot.stamps.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Stamps"; String: "1"; Components: not plugins\stamps

[CustomMessages]
stamps=Stamps plug-in (beta)
en.stamps=Stamps plug-in (beta)
