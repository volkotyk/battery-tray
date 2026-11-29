# BatteryTray

A small Windows tray app that shows the battery level of a SteelSeries Arctis 7P headset
and a Razer Basilisk Ultimate mouse. Each device gets its own 16 px icon.

No vendor software is needed: the app talks to the devices over HID directly.

![The two icons on a Windows 11 taskbar: mouse 100 % on the cable, headset 72 %](docs/tray.png)

A screenshot of the real taskbar, enlarged 4x: the mouse charges on the cable at 100 %, the headset has 72 %.

Hover an icon to see its tooltip (screenshots, enlarged 2x):

<img src="docs/tooltip-mouse.png" alt="Tooltip: Basilisk Ultimate: 100%, charging (cable/dock)">

<img src="docs/tooltip-headset.png" alt="Tooltip: Arctis 7P: 71%">

## What the icons show

The digits show the level in percent. Below them are the device glyph (headset or mouse) and a level bar.

| Icon | Meaning |
|---|---|
| <img src="docs/level.png" width="80" alt="72"> | level in percent, green bar |
| <img src="docs/low.png" width="80" alt="28"> <img src="docs/critical.png" width="80" alt="12"> | amber at 30 % or less, red at 15 % or less |
| <img src="docs/charging.gif" width="80" alt="charging"> | charging: the cyan bar fills from the level to full, one step every 0.5 s; at 100 % it stays full |
| <img src="docs/asleep.png" width="80" alt="Zz"> | the mouse does not answer for 2 minutes (asleep or switched off) |
| <img src="docs/off.png" width="80" alt="off"> | the headset is off |
| <img src="docs/missing.png" width="80" alt="--"> | receiver or dongle not found |

The images in `docs/` come from the app's own icon code.
To make them again after a change in `src/Icons.cs`, run these commands in the repository folder:

```powershell
dotnet run --project probe -- icons docs
python docs/make-gif.py
```

`make-gif.py` needs [Pillow](https://pypi.org/project/pillow/).

While a device is silent, the bar keeps the last known level in grey.
The tooltip shows the device name, the level and the connection.

Windows notifications appear once at 20 % and once at 10 %.
They come again after the level goes above 25 % or the device charges.

## Supported devices

Tested only on this hardware:

| Device | USB ID | Request | Reply |
|---|---|---|---|
| SteelSeries Arctis 7P | `1038:12D5`, interface 3, usage `FF43:0202` | output report `06 12` | `06 12 <status> <percent> <power> 00 00 <mV lo> <mV hi>`; status `03` on, `01` off; power `03` battery, `01` cable |
| Razer Basilisk Ultimate | `1532:0086` (cable/dock), `1532:0088` (receiver), interface 0 | 90-byte feature report, transaction `1F`, class `07`, id `80` (level 0-255) and `84` (charging) | Razer status `02` = OK, `04` = mouse does not answer |

The Arctis request comes from [HeadsetControl](https://github.com/Sapd/HeadsetControl).
The Razer report layout comes from [openrazer](https://github.com/openrazer/openrazer).
The Arctis power byte was found on real hardware and is not in HeadsetControl.

## Download

[Releases](https://github.com/volkotyk/battery-tray/releases) have two exes:
`BatteryTray-selfcontained.exe` runs without .NET, `BatteryTray.exe` needs the .NET 8 Desktop Runtime.
GitHub Actions builds both and signs their build provenance. Check a file with:

```powershell
gh attestation verify BatteryTray-selfcontained.exe --repo volkotyk/battery-tray
```

## Build

Requires the .NET 8 SDK on Windows. Run the command in the repository folder:

```powershell
dotnet publish src/BatteryTray.csproj -c Release -o publish
```

The result is one framework-dependent `publish\BatteryTray.exe` (about 190 KB).
It needs the .NET 8 Desktop Runtime.

## Use

- Start `BatteryTray.exe`. Right-click an icon for **Refresh**, **Start with Windows** and **Exit**.
- `--log` writes the raw device replies to `%LOCALAPPDATA%\BatteryTray\raw.log`.
- `probe/` is a console tool that reads both devices with the same code:
  `dotnet run --project probe -- watch 5` prints the state every 10 s for 5 minutes.

## Notes

- If the process starts with admin rights (for example with UAC off), it starts itself again
  with a normal-user token. HID access does not need admin rights.
- On the first start the app sets its two tray icons to "show on the taskbar".
  A later change in Settings > Personalization > Taskbar stays as you set it.
- Notifications use WinRT toasts with the AppUserModelID `BatteryTray`,
  registered under `HKCU\Software\Classes\AppUserModelId`.
- Other software that talks to the same Razer device (for example OpenRGB) can run at the same time.
  The app accepts only the reply to its own command.

## License

[MIT](LICENSE)
