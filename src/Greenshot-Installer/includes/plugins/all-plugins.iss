; Every plugin is installed, the components only decide which ones are switched on: Greenshot reads the ones which weren't chosen from
; this file (PluginSetupChoice.cs) and lists them in the settings, where the user can switch them on without running the setup again.
; See docs/vNext/plugins-and-destinations.md
#define PluginChoiceFile "{app}\Plugins\setup-choice.ini"

[InstallDelete]
; Written new by every setup, the [INI] entries only add keys
Type: files; Name: "{#PluginChoiceFile}"

[INI]
; Always there, so Greenshot can tell "everything was chosen" from "not installed by this setup"
Filename: {#PluginChoiceFile}; Section: "Setup"; Key: "Version"; String: "{#Version}"

[UninstallDelete]
Type: files; Name: "{#PluginChoiceFile}"
Type: dirifempty; Name: "{app}\Plugins"
Type: dirifempty; Name: "{app}"

#include "atlassian.iss"
#include "box.iss"
#include "collage.iss"
; The custom uploader is not delivered yet: uncomment the next line and remove GreenshotDeliverPlugin from its csproj
;#include "customuploader.iss"
#include "dropbox.iss"
#include "externalcommand.iss"
#include "greenboard.iss"
#include "office.iss"
#include "pdf.iss"
#include "print.iss"
#include "recipeeditor.iss"
#include "stamps.iss"
#include "rapidocr.iss"
#include "t3code.iss"
#include "zxing.iss"
