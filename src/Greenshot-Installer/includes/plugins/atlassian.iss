[Components]
Name: "plugins\atlassian"; Description: {cm:atlassian}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.Atlassian\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.Atlassian; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.Atlassian\Languages\greenshot.atlassian.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "Atlassian"; String: "1"; Components: not plugins\atlassian

[CustomMessages]
; Jira and Confluence were two plug-ins up to 1.4
atlassian=Jira and Confluence plug-in
en.atlassian=Jira and Confluence plug-in
de.atlassian=Jira- und Confluence-Plug-in
