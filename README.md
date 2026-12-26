# Aurora RGB

Aurora RGB is an unofficial, independent Windows lighting control front-end for select motherboards and DDR5 memory. It provides a clean, compact WinForms UI (`.NET Framework 4.x x64`) for global lighting, per-zone motherboard control, and memory lighting, with saved configurations.

> Aurora RGB is not affiliated with, endorsed by, or sponsored by any motherboard, memory, or lighting vendor. All third-party product names and trademarks belong to their respective owners.

## Why this repository ships no binaries or vendor DLLs

Aurora RGB talks to the lighting runtime that is already installed on the machine (the board vendor's control-center libraries and the `gdrv3` driver service). Those runtime files are proprietary to their vendor and are **not** redistributed here.

This repository contains only our own source code, build scripts, installer script, documentation, and a hash list of the runtime files we expect to find locally. At build time, `prepare-deps.ps1` copies the needed runtime files from **your own** installed vendor control-center folder into the ignored `vendor/` directory. Nothing proprietary is committed or published.

## Requirements

- Windows 10/11 x64, .NET Framework 4.x (the C# compiler shipped with Windows is enough).
- Administrator rights for the app (it uses SMBus / the `gdrv3` service).
- The board vendor's control-center software installed (it provides the runtime DLLs, XML configs, and `gdrv3` driver service).

## Quick start (build locally)

```powershell
git clone https://github.com/rio0576/aurora-rgb.git
cd aurora-rgb

# 1) Copy runtime dependencies from your own vendor install
#    Default path: C:\Program Files\GIGABYTE\Control Center
powershell -ExecutionPolicy Bypass -File .\prepare-deps.ps1

# 2) Build the app (output: build\AuroraRGB\AuroraRGB.exe)
powershell -ExecutionPolicy Bypass -File .\build.ps1

# 3) Optional: build the NSIS installer (output: installer\AuroraRGB-Setup.exe)
makensis /INPUTCHARSET UTF8 .\installer\AuroraRGB.nsi
```

Run `build\AuroraRGB\AuroraRGB.exe` as Administrator. The installer installs to `C:\Program Files\AuroraRGB`, creates Start-menu and desktop shortcuts, and registers an uninstaller.

If your vendor control center is installed elsewhere, pass the folder explicitly:

```powershell
powershell -ExecutionPolicy Bypass -File .\prepare-deps.ps1 -GccDir "D:\Path\To\ControlCenter"
```

## Usage

- **Global control**: set effect, color, brightness, speed for all motherboard zones and memory, or use quick colors.
- **Memory · G.SKILL DDR5**: controls DDR5 memory lighting (ENE controller path). Static, breathing, flashing, dynamic flashing, cycle, rainbow wave, AORUS rainbow, cold rainbow, off.
- **Zones (PCH LED, LED_C, D_LED1, D_LED2)**: per-zone effect, up to 3 colors, brightness, speed.
- **Save**: writes motherboard settings to `usdata2.xml` and memory settings to `memcfg.txt` in the app folder; they are restored on next launch.

## Compatibility

Verified on `B650E AORUS ELITE X AX ICE` (`A_B650_REF`, controller `IT5701`) with `G.SKILL DDR5` (ENE controller, DIMM 2 / LED 8). The underlying runtime covers more boards and controllers, but other models, firmware versions, and memory brands must be tested individually.

## Project layout

| Path | Contents |
|---|---|
| `src/Program.cs` | Entire application: UI, responsive layout, device wrappers |
| `src/app.manifest` | `requireAdministrator`, PerMonitorV2 DPI awareness |
| `prepare-deps.ps1` | Copies required vendor runtime files from your own install into `vendor/` (never committed) |
| `build.ps1` | Compiles the app with the Windows C# compiler |
| `installer/AuroraRGB.nsi` | NSIS installer script |
| `installer/deps-manifest.txt` | Name / size / SHA-256 list of the expected runtime files |
| `assets/aurora-icon.ico` | Application / installer icon (multi-size) |

## Technical notes

- The app loads the runtime libraries via reflection and falls back to IL-based discovery of the interfaces used for motherboard and ENE memory control.
- DPI and window scaling: the layout uses a 1080×870 design coordinate system; maximize scales all controls proportionally.
- Low-integrity directories: if files inherit a Low integrity label, run from a normal folder or run `icacls AuroraRGB.exe /setintegritylevel H` before launching as Administrator.


## Autostart / restore after logon

The installer registers a per-user Scheduled Task (`AuroraRGB`, ONLOGON, HighestAvailable, 20 s delay) that runs `AuroraRGB.exe --autostart` silently. On startup the app ensures the `gdrv3` service is running, applies saved motherboard (`usdata2.xml`) and memory (`memcfg.txt`) settings, writes `startup_apply.txt` / `autostart_done.txt`, then exits. The uninstaller removes the task.

## License

MIT — see [LICENSE](LICENSE). Third-party vendor runtime files remain under their own licenses and are not part of this project.
