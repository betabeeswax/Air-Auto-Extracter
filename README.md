# Air AE (Air Auto Extractor) 4.0

Air AE is a Windows system-tray archive extractor. It watches your Downloads folder, waits for new downloads to finish, and then either asks before extraction or extracts automatically.

## Supported archive and compression formats

Air AE uses [SharpCompress](https://www.nuget.org/packages/SharpCompress/) and includes format switches in Settings for:

- ZIP (.zip)
- 7-Zip (.7z)
- RAR (.rar)
- TAR and TAR bundles (.tar, .tgz, .tbz, .tbz2, .txz, .tar.gz, .tar.bz2, .tar.xz, .tar.zst)
- GZip (.gz)
- BZip2 (.bz2)
- XZ (.xz)
- Zstandard (.zst)
- LZ / LZIP (.lz, .lzma, .lzip)
- ARC (.arc)
- ARJ (.arj)
- ACE (.ace)
- LZW (.z)

Some encrypted or multi-volume archives may require additional handling and are not guaranteed to work.

## Features

- Watches Downloads for new supported archives and waits until the file size is stable before processing.
- Choose which archive format groups Air AE watches in Settings.
- Choose automatic extraction or **Ask before extracting each new archive**.
- Runs in the Windows system tray and can start with Windows.
- Existing archives are not automatically extracted at startup.
- Extract one archive manually or extract all enabled formats in Downloads.
- Separate folder per archive (default) or direct extraction into the selected folder.
- Never intentionally overwrites existing files; direct mode uses unique names.
- Rejects archive paths that attempt to write outside the destination folder.
- Keeps original archives by default; optional deletion only after successful extraction.
- Saves settings and extraction history under %LOCALAPPDATA%\AirAE.

## Install

Download AirAE-Setup-x64.exe from the GitHub Releases page and run it. The installer creates a Start Menu shortcut and can optionally create a desktop shortcut. It installs per-user and does not require administrator access.

A portable AirAE.exe is also published for users who do not want to install it.

## Build

Requires the .NET 8 SDK, Node.js 20, and Inno Setup 6 on Windows.

The GitHub Actions workflow:
1. Generates the Windows ICO from assets/airae-logo.svg.
2. Publishes a self-contained Windows x64 executable.
3. Builds the installer with Inno Setup.
4. Uploads both the installer and portable EXE as build artifacts.
5. Publishes a GitHub Release when changes are pushed to main.

## Safety notes

Air AE validates each archive entry path before writing it, blocks path traversal, and does not overwrite existing files. Archive extraction can still consume substantial disk space; only extract archives from sources you trust.
