# Voidburn Launcher

Windows launcher source for connecting to the Voidburn game server with RuneLite through RSProx.

## Download

Get [Voidburn 2.1.19 for Windows](https://github.com/GazpaNova/VoidburnLauncher/releases/tag/v2.1.19). Extract the ZIP and run **VoidburnSetup.exe**, then choose **Install and Play**. Use the Voidburn desktop shortcut for later sessions.

The installer is unsigned in Windows. Hosting it here makes the source and release files available for review. Antivirus products can still flag the download.

Check the release ZIP in PowerShell:

```powershell
Get-FileHash .\Voidburn-2.1.19-Windows.zip -Algorithm SHA256
```

The ZIP should have this SHA-256:

```text
F04304FEBB42BF76DBF338F434C62338DF6D28420A64B54B2D80882F2EC7E7A3
```

The extracted installer should have this SHA-256:

```text
A893A5593E6BE0AA6C7EA928F611908D9CECA9F7EB8342DC02D22A29F9E10D6F
```

Version 2.1.19 targets OSRS revision 243 with RuneLite 1.13.10 and the verified RSProx 1.0.6 runtime. Existing profiles and bundled add-ons are retained. It must be used with the matching revision-243 gateway.

## What the launcher does

- Prepares a separate client profile under `%LOCALAPPDATA%\Voidburn` and opens RuneLite at the Voidburn login.
- Downloads the [official RSProx setup](https://github.com/blurite/rsprox/releases/tag/v1.0) when the Java dependency is missing or needs repair. It checks the download against a pinned SHA-256 before running it.
- Fetches the pinned RSProx runtime libraries from the upstream CDN or the Voidburn mirror. Both sources must match the same hashes in [RuntimeFiles.txt](RuntimeFiles.txt).
- Checks the Voidburn update feed on startup. [AutoUpdate.cs](AutoUpdate.cs) verifies the feed signature and the download's size, checksum, and executable version. This is separate from Windows code signing.
- Login Utilities keeps a remembered session token encrypted for the current Windows account. Use **Login Utilities → Forget account** in RuneLite to clear it.

## MOTD welcome panel

Version 2.1.19 bundles the Voidburn MOTD plugin and configures its authenticated secure gateway endpoint. On first launch it downloads and verifies the official Eclipse Temurin Java 21 JDK (about 196 MiB), including the JAR-signing module required by RSProx. It uses this private runtime without changing system Java. Existing profile settings and other add-ons are preserved.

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


## Optional session recording

Recording is **off by default**, independently for each Windows profile. Open the setup executable (or `%LOCALAPPDATA%\Voidburn\Voidburn.exe` without `--play`), tick **Record sessions**, then close it. The setting saves immediately and applies on the next normal launch. Normal startup still opens the game directly.

Use **Open recordings**, or browse to `%LOCALAPPDATA%\Voidburn\profile\.rsprox\binary\Voidburn`, after logging out to retrieve the session's `.bin`. Files stay local; there is no automatic upload. Turning recording off keeps existing files.

The per-profile `voidburn-recording.txt` preference overrides only Voidburn's `export_binaries` flag during target refresh. Downloaded defaults cannot opt a player in. Other targets keep their settings. `Voidburn.exe --recording on` / `off` changes the same preference without opening the setup UI.

Run `VoidburnSetup.exe --recording-self-test <report-path>` for isolated opt-in, refresh, profile isolation and opt-out regressions.
## Windows startup repair (2.1.19)

Tracks the actual RuneLite client across the intermediate launcher JVM exiting. Windows uses the bundled JDK's process metadata when process arguments are unavailable. Matching is restricted to the session's local game endpoint; other RuneLite windows are ignored. A short handoff grace period prevents premature proxy cleanup.

The fix was verified with a live Windows launch and login. Run the pure session-matching regressions with javac/java against tests/BootstrapLifecycleTest.java.
