# Voidburn Launcher

Windows launcher source for connecting to the Voidburn game server with RuneLite through RSProx.

## Download

Get [Voidburn 2.1.17 for Windows](https://github.com/GazpaNova/VoidburnLauncher/releases/tag/v2.1.17). Extract the ZIP and run **VoidburnSetup.exe**, then choose **Install and Play**. Use the Voidburn desktop shortcut for later sessions.

The installer is unsigned in Windows. Hosting it here makes the source and release files available for review. Antivirus products can still flag the download.

Check the release ZIP in PowerShell:

```powershell
Get-FileHash .\Voidburn-2.1.17-Windows.zip -Algorithm SHA256
```

The ZIP should have this SHA-256:

```text
BDF1195672133C97F1F2BB5310BF2E18414BA3B57462905FE072CD101664645F
```

The extracted installer should have this SHA-256:

```text
EA21907577E4B82478D6444C7E3E5C0192BFE1F33822CBC929FBDD0D42B93844
```

Version 2.1.17 targets OSRS revision 243 with RuneLite 1.13.10 and the verified RSProx 1.0.6 runtime. Existing profiles and bundled add-ons are retained. It must be used with the matching revision-243 gateway.

## What the launcher does

- Prepares a separate client profile under `%LOCALAPPDATA%\Voidburn` and opens RuneLite at the Voidburn login.
- Downloads the [official RSProx setup](https://github.com/blurite/rsprox/releases/tag/v1.0) when the Java dependency is missing or needs repair. It checks the download against a pinned SHA-256 before running it.
- Fetches the pinned RSProx runtime libraries from the upstream CDN or the Voidburn mirror. Both sources must match the same hashes in [RuntimeFiles.txt](RuntimeFiles.txt).
- Checks the Voidburn update feed on startup. [AutoUpdate.cs](AutoUpdate.cs) verifies the feed signature and the download's size, checksum, and executable version. This is separate from Windows code signing.
- Login Utilities keeps a remembered session token encrypted for the current Windows account. Use **Login Utilities → Forget account** in RuneLite to clear it.

## MOTD welcome panel

Version 2.1.17 bundles the Voidburn MOTD plugin and configures its authenticated secure gateway endpoint. On first launch it downloads and verifies the official Eclipse Temurin Java 21 JDK (about 196 MiB), including the JAR-signing module required by RSProx. It uses this private runtime without changing system Java. Existing profile settings and other add-ons are preserved.

The new plugin source is in [addons/motd](addons/motd). Its thin JAR is included as VoidburnMotd.jar. Java download pins and validation are in [JavaRuntime.cs](JavaRuntime.cs); plugin installation/profile configuration is in [MotdAddon.cs](MotdAddon.cs). This release does not claim to resolve antivirus false positives.

## Build from source

Run this from the repository root on 64-bit Windows with .NET Framework 4.8 and its C# compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`.

```powershell
New-Item -ItemType Directory -Force .\build | Out-Null
.\build.ps1 -Output (Join-Path $PWD 'build\VoidburnSetup.exe')
```

The launcher build uses the checked-in JARs and YamlDotNet DLL as pinned inputs, so it can compile offline. [VoidburnBootstrap.java](VoidburnBootstrap.java) and [addons/](addons/) contain the Java sources for the bootstrap and bundled Voidburn add-ons. [BUILD-INPUTS.sha256](BUILD-INPUTS.sha256) lists the hashes of the bundled binary inputs. The C# build can produce a different EXE checksum because of compiler metadata. Use the release checksums above to verify the published download.

Third-party projects and terms are listed in [Licenses.txt](Licenses.txt) and [the ASM notice](vendor/ASM-LICENSE.txt). See the original projects for [RSProx](https://github.com/blurite/rsprox), [RuneLite](https://github.com/runelite/runelite), and [YamlDotNet](https://github.com/aaubry/YamlDotNet).

## Barrows puzzles

Enable **Show Puzzle Answer** in RuneLite under **Barrows Brothers**. The bundled compatibility add-on retries after the puzzle window opens so the built-in overlay can highlight the answer as soon as the puzzle models arrive.

## Troubleshooting

Setup errors are recorded in `%LOCALAPPDATA%\Voidburn\setup.log`. If you share a log, send the relevant error and omit account information and profile files.

