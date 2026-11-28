# J-Runner with Extras — Tweaks fork

A lightly modified build of **J-Runner with Extras V3.3.0-r4** (MIT, originally by Octal450,
built on Swizzy's/xeBuild work), with a handful of workflow and safety tweaks.
Source base: tag `V3.3.0-r4` of `Octal450/J-Runner-with-Extras`.

This is a personal maintenance fork. It is **not** affiliated with Octal450 or Team Xecuter.

## Why this fork exists

V3.4.0 replaced the bundled XeLL payload (`xeBuild/data/xell-gggggg.bin`) with an upstream
Free60 rebuild. On at least one Trinity, that payload never brings the network interface up,
so booting XeLL with eject either stalls at `requesting dhcp...` or shows an address that
nothing on the LAN can reach — which breaks fetching the CPU key over the network.

Measured difference between the two bundled loaders:

| file | 3.3.0 | 3.4.0 |
|---|---|---|
| `xell-gggggg.bin` | `043effe5…` | `5457470c…` (79.7% of bytes differ) |
| `xell-2f.bin` | `367d4dae…` | `205308c5…` |

So this fork stays on the 3.3.0 line, where that payload works.

## Tweaks in this build

1. **`Tools → Compare 2-4 NAND dumps...`** — multi-select dialog that hashes up to four dumps
   (same `find_bad_blocks_b` + MD5 path as the built-in 2-file compare), groups them by hash
   and prints a verdict: at least two agreeing = safe to use, all differing = do not flash.
2. **Auto-selected patches on board detection** — `UsbdSec` always (non-retail),
   `Key Fix` on Corona/Winchester. Each selection is logged.
   **XL USB / XL HDD / XL Both are deliberately left manual.**
3. **glitch2 selects RGH3 by default**, with a log line warning to untick it for a
   chip-based RGH2 install.

## Not changed

- No Krypton/theme libraries, no UI restyle (yet).
- Update check: unchanged. Launch with `/noupdate` (or hold Shift) to skip it.
- `launch.ini` handling: unchanged — it is user-generated and lives on `Hdd1:\launch.ini`.

## Build

Requires Visual Studio 2022 Build Tools (managed desktop workload) and a .NET Framework
targeting pack. The project targets `v4.5.2` upstream; this fork retargets it to `v4.8`
(no behavioural change on Windows 10/11, and 4.5.2 has no installable targeting pack).

```
nuget restore JRunner.sln -PackagesDirectory packages
msbuild JRunner.sln /p:Configuration=Release /p:Platform=x86
```

`bin\Release\JRunner.exe` must be placed in a folder containing `xeBuild\` and `common\`
(i.e. over an existing J-Runner-with-Extras install).

## License

MIT — see `LICENSE`. Upstream copyright remains with its authors; this fork only adds the
tweaks listed above.
