[Components]
Name: "plugins\pdf"; Description: {cm:pdf}; Types: default full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Pdf\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Pdf; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.Pdf\Languages\greenshot.pdf.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Pdf"; String: "1"; Components: not plugins\pdf

[CustomMessages]
pdf=PDF export plug-in
en.pdf=PDF export plug-in
de.pdf=PDF-Export-Plug-in
