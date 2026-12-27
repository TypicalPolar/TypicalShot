[Components]
Name: "plugins\greenboard"; Description: {cm:greenboard}; Types: full custom; Flags: disablenouninstallwarning

[Files]
; The plugin and the libraries only it uses; the build removed its copies of the files Greenshot itself installs
Source: {#PluginDir}\Greenshot.Plugin.GreenBoard\*.dll; DestDir: {app}\Plugins\Greenshot.Plugin.GreenBoard; Flags: {#DefaultInstallFlags};
Source: {#SolutionDir}\Greenshot.Plugin.GreenBoard\Languages\greenshot.greenboard.*.ini; DestDir: {app}\Languages; Flags: {#DefaultInstallFlags};
; The licenses of SkiaSharp (the animations)
Source: {#SolutionDir}\Greenshot.Plugin.GreenBoard\Licenses\*; DestDir: {app}\Plugins\Greenshot.Plugin.GreenBoard\Licenses; Flags: {#DefaultInstallFlags};

[UninstallDelete]
// The downloaded animation player (libSkiaSharp.dll) next to greenshot.ini; the Animations folder holds the user's own files and stays
Type: filesandordirs; Name: "{userappdata}\TypicalShot\Skia"

[INI]
; Not chosen: installed, but switched off until the user switches it on in the settings (see all-plugins.iss)
Filename: {#PluginChoiceFile}; Section: "SwitchedOff"; Key: "GreenBoard"; String: "1"; Components: not plugins\greenboard

[CustomMessages]
greenboard=GreenBoard plug-in (beta)
en.greenboard=GreenBoard plug-in (beta)
