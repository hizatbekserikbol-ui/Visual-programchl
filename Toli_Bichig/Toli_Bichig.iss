[Setup]
AppName=Toli Bichig
AppVersion=1.0.0
DefaultDirName={autopf}\Toli_Bichig
DefaultGroupName=Toli Bichig
OutputDir=installer_out
OutputBaseFilename=Toli_Bichig_Setup
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin

[Files]
Source: "bin\Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Database\*"; DestDir: "{app}\Database"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Toli Bichig"; Filename: "{app}\Toli_Bichig.exe"
Name: "{autodesktop}\Toli Bichig"; Filename: "{app}\Toli_Bichig.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked
