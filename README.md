# Offline Sticky Notes

A small Windows desktop sticky-notes app built with **C# WinForms** and targeting **.NET Framework 4.8**. It is designed for Windows 11 Home and works without an internet connection.

## Features

- Create multiple independent sticky-note windows.
- Five note colors: yellow, pink, blue, green, and lavender.
- Notes stay on top by default; the pin button toggles this.
- Drag notes by the top bar and resize them from the bottom-right corner.
- Automatic local saving while typing, moving, resizing, or changing colors.
- Tray menu: New note, Show all notes, Hide all notes, and Exit.
- Right-click a note for additional actions, including deleting it.
- No network access, cloud sync, telemetry, account, or update service is included.

## Run on Windows 11 Home

1. Extract the complete folder to a location where you can write files.
2. Double-click `Launch.bat`.
3. On first launch, the script builds `dist\OfflineStickyNotes.exe` using the .NET Framework C# compiler already installed with the .NET Framework developer tools. Then it starts the app.
4. After the first build, you can launch `dist\OfflineStickyNotes.exe` directly.

You can also open PowerShell in this folder and run:

```powershell
.\Build.ps1
.\dist\OfflineStickyNotes.exe
```

The app targets .NET Framework 4.8 and does not require .NET 6/7/8 or a separate runtime bundle. If `csc.exe` is missing on the PC, install the **.NET Framework 4.8 Developer Pack** or open `OfflineStickyNotes.csproj` in Visual Studio and build the Release configuration.

## Where notes are stored

Notes are saved as XML in:

```text
%LOCALAPPDATA%\OfflineStickyNotes\notes.xml
```

The file stays on the PC. Copy it to back up your notes. Uninstalling or deleting the app folder does not automatically delete this data file.

## Controls

- `+` — create a note
- `●` — choose a note color
- `◆` / `◇` — toggle always-on-top
- `—` — hide this note to the system tray
- Right-click — new note, colors, always-on-top, or delete
- Tray icon — show or hide all notes, create a note, or exit

## Build details

- Target: .NET Framework 4.8
- UI: Windows Forms
- Platform: AnyCPU
- External packages: none
- Network-related code/dependencies: none
