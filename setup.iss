[Setup]
AppName=ThaiTTS
AppVersion=1.0
DefaultDirName={autopf}\ThaiTTS
DefaultGroupName=ThaiTTS
OutputDir=Output
OutputBaseFilename=ThaiTTS_Setup
SetupIconFile=appicon_rounded.ico
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "dist\edge-tts.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\ThaiTTS"; Filename: "{app}\ThaiTTS.exe"; IconFilename: "{app}\appicon_rounded.ico"
Name: "{autodesktop}\ThaiTTS"; Filename: "{app}\ThaiTTS.exe"; IconFilename: "{app}\appicon_rounded.ico"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
