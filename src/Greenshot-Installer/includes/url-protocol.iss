; The typicalshot: URL protocol, e.g. typicalshot://log?search=HDR opens the log viewer filtered on HDR.
; typicalshot-proxy.exe passes the URL to TypicalShot (or starts it), which only accepts the commands a web page may run
; (see IpcSecurityDispatcher and docs/vNext/greenshot-proxy-and-integration.md).
; Registry keys are case-insensitive: the file type ProgIDs must never be called "typicalshot"

[Registry]
Root: HKA; Subkey: Software\Classes\typicalshot; ValueType: string; ValueName: ""; ValueData: "URL:TypicalShot Protocol"; Flags: uninsdeletekey noerror
Root: HKA; Subkey: Software\Classes\typicalshot; ValueType: string; ValueName: "URL Protocol"; ValueData: ""; Flags: noerror
Root: HKA; Subkey: Software\Classes\typicalshot\DefaultIcon; ValueType: string; ValueName: ""; ValueData: """{app}\TypicalShot.exe"",0"; Flags: noerror
Root: HKA; Subkey: Software\Classes\typicalshot\shell\open\command; ValueType: string; ValueName: ""; ValueData: """{app}\typicalshot-proxy.exe"" ""%1"""; Flags: noerror
Root: HKA; Subkey: Software\TypicalShot\Capabilities\URLAssociations; ValueType: string; ValueName: "typicalshot"; ValueData: "typicalshot"; Flags: noerror
