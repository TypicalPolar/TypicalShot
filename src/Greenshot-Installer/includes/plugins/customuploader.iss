[Components]
Name: "plugins\customuploader"; Description: {cm:customuploader}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.CustomUploader\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.CustomUploader; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.CustomUploader\Languages\greenshot.customuploader.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "CustomUploader"; String: "1"; Components: not plugins\customuploader

[CustomMessages]
customuploader=Custom uploader plug-in (beta)
en.customuploader=Custom uploader plug-in (beta)
