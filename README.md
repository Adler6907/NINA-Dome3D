# Dome3D

**1.2.0.2:** Fix standalone HelixToolkit resolution without Point3D; retain compass file-lock fix.

**Important: one-time migration from 1.2.0.0.** The direct Plugin Manager update to 1.2.0.2 can fail because the running 1.2.0.0 version holds `CompassN.png` or `CompassS.png` open. Uninstall 1.2.0.0, restart N.I.N.A., install 1.2.0.2, then restart again. See [the installation instructions](#one-time-migration-from-1200) below. New installations do not require this workaround.

Dome3D shows your telescope and mount moving in real time in N.I.N.A. It is designed to fully replace the Point3D imaging panel. **No dome is required.** A connected dome adds its azimuth and shutter state.

**Introduced in 1.2.0.0** · Place a guide scope anywhere around its host tube and set the imaging train angle of each Newtonian independently. Return to the same sections and scroll position when switching between Imaging and plugin settings. Hover over a label or control for a localized explanation, measurement advice and valid values. All 36 supported languages and regional variants are covered.

Double-click the model in the offline preview or Imaging to switch to the telescope view. Double-click again to return to 3D. You can hide the switch in both windows. The front transparency slider now sits below the settings preview. Version 1.2.0.0 also added an adjustable slit bottom and a longer primary mirror housing on the truss RC. [Complete changes](CHANGELOG.md) · [Versionsverlauf auf Deutsch](docs/Verlauf.md)

[Releases](https://github.com/Adler6907/NINA-Dome3D/releases) · [Installation](#installation) · [Showcase](#showcase) · [Release notes](CHANGELOG.md) · [Anleitung auf Deutsch](INSTALLATION.txt)

[Point3D](https://github.com/FlyingKiwis/Nina.Point3D) and Dome3D have separate plugin IDs and settings. Based on Point3D by Drew McDermott and Green Swamp Server by Rob Morgan. Developed with AI assistance.

## Showcase

### Plugin settings · 1.2.0.0

![Dome3D settings with a piggyback mounting angle, side-by-side telescopes, aperture views and display options](docs/showcase/showcase1.png)

### Imaging panels · 1.2.0.0

![Four Dome3D imaging panel views showing roll-off roofs and domes with different telescopes and piers](docs/showcase/showcase2.png)

<details>
<summary>Earlier versions</summary>

### Side-by-side telescopes on a bent pier · 1.0.1.0

![Dome3D 1.0.1.0 in N.I.N.A. showing two telescopes side by side on a round bent pier inside an open dome](docs/showcase/SideBySide.png)

*The offline preview shows the dome at 132° with the shutter open. The estimated tube gap of −2.3 mm flags a possible overlap in the model. Check actual clearance separately. The estimate excludes cameras and focusers.*

### Three telescopes on a shared plate

![Closed-tube RC with a small telescope on top and a refractor beside it](docs/showcase/ThreeScopes.png)

*Illustration rendered from Dome3D’s own models.*

### Imaging panel · 1.0.0.0

![Live telescope and dome](docs/showcase/Imaging.png)

### Single-telescope settings · 1.0.0.0

![Equipment configuration and offline preview for a single telescope](docs/showcase/Settings.png)

</details>

Opening is amber, closing is green. Flashing red signals an error or unknown state. The half-open position is symbolic. Always check actual clearance and device status.

**1.2.0.2 · Windows · N.I.N.A. · Andreas Schminder @adler_69**

Open the Dome3D panel in Imaging. Drag to orbit and use the mouse wheel to zoom. The telescope follows mount telemetry. Connecting a dome adds the enclosure, azimuth and shutter state. The half-open shutter indicates movement or an unknown state rather than a measured travel distance.

Under **Plugins → Dome3D → Settings**, the **Front transparency** slider below the preview opens the dome or roof like a section drawing in both windows. A plane facing you moves through the building from the front to the back. Everything before it disappears with a soft edge, including the walls, the shutter, the frame, the wall marks and the track. At 0 % the building is complete, at about 50 % the telescope is usually in full view with the far side behind it, and at 100 % the building is gone. The cut follows your point of view when you orbit. Red warnings are never cut away. The value is saved in the N.I.N.A. profile.

Double-click the model to see **Telescope view**. Double-click again to return to your original 3D camera angle. This works independently in the offline preview and in Imaging. Turn off **Show the telescope view switch** in the display section to hide the switch in both windows. Double-clicking still works.

Each telescope has its own circle. The circle is the mirror or lens, seen from behind the telescope with the zenith up. Blue is free sky. The part covered by the dome or roof, the shutter or the wall is coloured. **Centre** is the share of the aperture that a star at the image centre reaches, **Corner** the share at the worst edge of the field. The soft border between the colours is blocked for only part of the image.

The main telescope takes its aperture from the focal length and f-ratio in N.I.N.A., and its field of view from the camera. Enter **Aperture** and **Field of view (diagonal)** under Plugins → Dome3D to override them, and for the second and piggyback telescopes. At 0 those use the tube diameter, marked ≈, and the image centre only. The result is only as accurate as the entered dome, mount and telescope dimensions. Central obstructions and other telescopes are not included. While the shutter moves or its state is unknown, the values are symbolic. Imaging requires valid mount coordinates, enclosure data and valid geometry. The offline preview uses a simulated pose and the camera dimensions in the profile.

This is a visual aid. Never infer mechanical clearance or safe operation from the scene. The plugin sends no equipment commands.

## Installation

For a published version, choose the compiled ZIP from its release assets. For source packages, see [Local build and test installation](#local-build-and-test-installation). The two automatically generated source archives are for developers. Close N.I.N.A., back up any existing Dome3D folder outside the plugin directory and extract the contents of the release ZIP into `%LOCALAPPDATA%\NINA\Plugins\3.0.0\Dome3D`. The folder should contain `Dome3D.dll`, `HelixToolkit.Wpf.dll` and `Resources` directly. Restart N.I.N.A. and check the version under Plugins.

The stable plugin ID keeps existing Dome3D profiles. Side-by-side, piggyback, round and bent pier and roll-off roof options are initially off. The developer build procedure is [below](#local-build-and-test-installation).

### One-time migration from 1.2.0.0

A direct in-place update from 1.2.0.0 to 1.2.0.2 failed in practical testing: the running old version can still hold compass PNG files open. The fix in 1.2.0.2 cannot release handles held by 1.2.0.0 before replacement.

1. End any imaging session and back up your N.I.N.A. profiles.
2. In the N.I.N.A. Plugin Manager, uninstall **Dome3D 1.2.0.0**.
3. Completely close and restart N.I.N.A.
4. Install **Dome3D 1.2.0.2** in the Plugin Manager and restart N.I.N.A. again.
5. Check the version, settings, 3D preview and Imaging panel.

If the uninstall itself fails because a file is locked, completely exit N.I.N.A. and move only the old `%LOCALAPPDATA%\NINA\Plugins\3.0.0\Dome3D` folder to a backup location outside the Plugins directory. Do not remove N.I.N.A. profiles or other plugins. Restart N.I.N.A. and install 1.2.0.2.

A fresh installation of 1.2.0.2 works without Point3D. The standalone fix was tested on a notebook and a MeLE mini PC; settings, preview and Imaging worked, both compass files could be renamed and restored while N.I.N.A. was running, and coexistence with Point3D was confirmed. An in-place Plugin Manager update from the corrected 1.2.0.1 test build to 1.2.0.2 passed; the direct update from 1.2.0.0 did not. The plugin identifier is unchanged. The one-time migration is necessary for the affected old version, not for fresh installations. [German instructions](INSTALLATION.txt).

## Offline preview

Open **Plugins → Dome3D → Settings** without connecting any device. Expand the model, side-by-side, piggyback, pier, dome, roll-off roof, orientation or display section. The 3D view uses the same scene builders and viewport as Imaging. The left column scrolls independently. In a narrow settings area the preview moves above the controls.

The eight sections and both scroll offsets are remembered for each loaded profile during the current N.I.N.A. session. Hover over a setting, its caption, or the corresponding slider or number field for help. The tooltips also work on disabled controls. They follow the N.I.N.A. language. The colour picker explains its HSV, RGB and HEX fields.

The preview updates as you drag a slider or type a valid value. Release the slider or confirm the entry to save it to the active profile. The camera, dome visibility, simulated azimuth and shutter selector in the preview are temporary. Orbit and zoom as in Imaging. **Reset view** restores automatic framing. The preview always shows a simulated telescope pose. It never follows live pointing or sends hardware commands.

The active profile supplies site latitude, dome radius, offsets and mount geometry. A missing or invalid radius falls back to 1400 mm with a default indicator. **Opening beyond zenith** accepts −85 to 85°. Use a negative value if the shutter stops before the zenith: −20 means the opening ends 20° short of it. An invalid slit width shows a warning and a substitute opening in the preview. These display values are never written back. An open shutter hides its panel, so choose **Closed** to inspect shutter opacity.

### Slit bottom above rotation ring

In the dome section, measure the vertical distance from the rotation ring to the bottom of the clear opening. A ring at 1360 mm and an opening beginning at 1765 mm give **405 mm**. Leave **0 mm** to retain the original shape. This profile setting affects only the round dome. The lower edge remains level across the full width. It also clips the rays in Telescope view. A moving or unknown shutter illustrates half of the remaining travel.

Enter 0–3000 mm. The corners must fit below the top of the shell and before the far stop. The preview marks an invalid value and shows a substitute. Imaging hides an invalid dome until the value is corrected.

## Plugin settings

Use a slider or type the exact value in the adjacent box. Press Enter or Tab to apply an edit, or Esc to restore the saved value. The field follows the thumb during a drag. Releasing it saves the value once. A decimal point or comma is accepted without digit grouping. The leftmost stop for pier height and base width sets 0 for automatic sizing.

Choose a pier preset, enter a six-digit RGB code or click the colour swatch. Each N.I.N.A. profile has its own pier colour, initially `#E8EBEE`. The top plate, fittings, camera and telescope keep their own finishes. The compass uses a circular surface aligned with the azimuth markings.

## Equipment

The optics menu offers a generic telescope, Newtonian reflector, refractor, closed-tube Ritchey-Chrétien, truss Ritchey-Chrétien and Schmidt-Cassegrain. Each instrument has its own colour in your N.I.N.A. profile. A separate focuser and cooled camera follow the end of the tube or the Newtonian side port.

| Setting in mm | Default | Meaning |
| --- | ---: | --- |
| Tube length and diameter | 0 | Use the model dimensions. Length excludes the imaging train. |
| Shift on saddle | 0 | Moves the telescope along the saddle (−1000 to 1000 mm). Positive is towards the front. |
| Imaging train length | 245 | Tube end to the back of the camera, with focuser, filter wheel and adapters (100–2000 mm). A longer train extends the drawtube. Below 245 mm the whole train is shortened proportionally. |
| Pier height | 1000 | Floor to top of plate including the 72 mm levelling assembly. Use 0 for automatic sizing. |
| Upper width | 300 | Nominal flat-to-flat size of the octagonal body. The circular top plate is 290 mm at this setting. |
| Base width | 0 | Compute the taper. About 500 mm for the default pier. A positive width overrides the calculation. |
| Plate to axis intersection | 330 | Estimated vertical rise. Set the measured height for your own installation. |
| Round pier | off | Circular instead of octagonal sections, for the straight and the bent pier. Widths are diameters. The access openings are omitted. |
| Bent pier | off | Replace the straight pier by a leaning column with an upper arm at a right angle. |
| Arm length | 600 | Bent pier only. Bend to mount flange, along the polar axis (300–3000 mm). |
| Arm width at mount | 240 | Bent pier only. The arm tapers from the upper width at the bend to this width (160–600 mm). |
| Camera body diameter | 110 | Scales the transverse dimensions of the imaging train without lengthening it. |

For the straight pier, the connected dome profile supplies the horizontal pier placement, pivot height and GEM axis offset for visualization. The local polar-axis displacement is compensated so that zero horizontal offsets centre the pier on the compass at any polar altitude. The dome, compass and grid always share Z=0. An explicit pier height always takes precedence. Only height 0 enables automatic sizing from wall height plus vertical offset minus mount rise (limited to 300–5000 mm); without valid calibration automatic height uses 1000 mm. In manual mode the displayed pivot height is pier height plus mount rise, so it may differ from the NINA vertical offset. Telescope dimensions remain available offline.

Existing profile keys and the plugin identifier are preserved. If you previously compensated for an attached camera in your tube length, enter just the length of the tube or reset that value to 0.

### Side-by-side telescopes

Open **Side-by-side telescopes** in the settings and tick the option to show a second telescope, for example an RC and an APO, on a common plate. It is off by default. The second telescope has its own optical design, colour, tube length, tube diameter, camera diameter, shift on the saddle and imaging train length. The model section still describes the main telescope.

| Setting in mm | Default | Meaning |
| --- | ---: | --- |
| Main telescope from DEC axis | 150 | DEC axis to the centre of the main tube (0–2000 mm). |
| Second telescope from DEC axis | 270 | DEC axis to the centre of the second tube, on the opposite side (0–2000 mm). |

Seen from the cameras with the plate below, the main telescope is on the left and the second on the right. **Swap sides** exchanges them. Both saddles stand on the same plane, so tubes of different diameters have their axes at different heights. The GEM axis length of the N.I.N.A. profile, if set, locates the axis of the main telescope and includes the plate. The two distances replace the lateral offset of the profile in the display only. Dome slaving in N.I.N.A. keeps using its own values.

The preview estimates the gap between the two tubes using their transverse outlines, including rings and dew shields. Negative values indicate possible overlap. Cameras, focusers and longitudinal shifts are excluded. Check physical clearance before operating equipment. The plate has a fixed depth of 306 mm and thickness of 60 mm, and its width follows the two distances.

### Piggyback telescope

Open **Piggyback telescope** and tick the option to carry another telescope on the main one, for example a guide scope. It is off by default and works with a single telescope or a side-by-side setup. With side-by-side telescopes, **On the second telescope** puts it on the other tube instead. It has its own optical design, colour, tube length, tube diameter, camera diameter, shift and imaging train length.

**Mounting angle** moves the guide scope, its saddle and bracket around the host tube. Its shift is relative to that tube. The optical axes stay parallel. The preview gap estimate uses the new guide scope position relative to the neighbouring telescope. It excludes cameras and focusers.

### Newtonian imaging train angle

Select **Reflector** to show **Imaging train angle** below the train length. Each Newtonian has its own setting, including the second and piggyback telescopes. The camera, focuser and diagonal move together.

Both angle controls accept 0–360°. Look from behind the relevant tube towards the opening with its saddle below. 0° and 360° are at the top, 90° on the right, 180° at the bottom and 270° on the left. Set the guide scope to 90° and the camera to 270° to put them on opposite sides. The active profile stores the values. Both default to 0°.

### Roll-off roof

Open **Roll-off roof** in the settings and tick the option to show a rectangular building with a sliding roof instead of the dome. It is off by default. The roof follows the shutter state of the connected dome driver: closed, open at the maximum opening, or half-way and coloured while moving. It needs neither the dome radius nor an azimuth. As with the dome, the Imaging panel shows it only while a dome device is connected.

| Setting | Default | Meaning |
| --- | ---: | --- |
| Building length | 3000 mm | Outside of the walls, along the roll direction (1000–20000 mm). |
| Building width | 3000 mm | Outside of the walls, across the roll direction (1000–20000 mm). |
| Wall height | 1200 mm | Floor to the top of the fixed walls (100–10000 mm). |
| Roll direction | 0° | Azimuth towards which the roof opens. 0 is north, 90 is east. |
| Maximum opening | 3000 mm | Travel of the roof when open (0–20000 mm). |
| Roof type | Gable | Gable, tilted (one slope) or flat. |
| Roof pitch | 25° | Slope of a gable or tilted roof (0–60°). |
| Side height below the eaves | 150 mm | Vertical part that moves with the roof (0–3000 mm). |
| Roof overhang | 200 mm | On all four sides (0–1000 mm). |
| Roof thickness | 80 mm | 20–500 mm. |
| Turn ridge or slope by 90° | off | The ridge normally runs along the roll direction. |
| Swap high side | off | Tilted roof only. |
| Track and outriggers | on | Rails on the walls and the frame that carries the open roof outside. |
| Outrigger length | 0 | 0 follows the maximum opening. The preview flags a shorter length. |
| Pairs of posts | 2 | Evenly spaced, the last pair at the end (0–10). |
| Beam and post width | 100 mm | 40–400 mm. |
| Pier from centre (roll direction) | 0 mm | Distance of the pier from the centre of the building, positive towards the opening side (−10000 to 10000 mm). |
| Pier from centre (to the right) | 0 mm | The same across the building, positive to the right when you look in the roll direction. With azimuth 0 this is east. |

The preview and the status line show the clear opening in millimetres and as a share of the building length. It is the travel minus the overhang, because the rear overhang still covers the interior at first. It does not consider the height of the telescope or the roof passing over it.

The building is centred on the compass, and the pier stands in its centre by default. Use the two pier settings to move it. They are measured along the walls, so they also fit a building that is not aligned with north. The preview warns if the shift puts the pier outside the walls. Horizontal offsets in the N.I.N.A. profile are added, so do not enter the same distance twice. The wall height of the building replaces the dome wall height in the pier calculation. The roof has its own colour. Wall colour and all opacities are shared with the dome section, and the dome opacity applies to the roof.

### Bent pier

The two sections always form a right angle. The upper arm lies on the polar axis, so the lower column leans from the vertical by the same angle. Dome3D uses the absolute site latitude or the manual polar altitude and applies the orientation correction. Internally the rotation is −polar altitude + Z offset. The arm points towards the elevated pole in both hemispheres. The mount bolts directly to the arm, so the base plate and fork are not shown.

With this option, pier height is measured along the leaning column from the floor to the bend (between centre lines), upper width is the width at the bend, base width 0 keeps that width down to the floor, and plate to axis intersection is measured from the flange along the polar axis. For zero Z offset, the axis intersection is therefore at *pier height × cos(polar altitude) + (arm length + plate to axis intersection) × sin(polar altitude)*. The settings preview shows the result. With pier height 0 the column length is calculated so that the intersection matches the profile (limited to 300–5000 mm).

The horizontal profile offsets locate the axis intersection. The foot of the column stands *(arm length + plate to axis intersection) × cos(polar altitude) − pier height × sin(polar altitude)* behind it. A negative value is in front, towards the pole. A short, wide column keeps a level footprint. Near the poles the lower column would lie almost flat, so the preview limits the footprint depth. Use the model as a visual approximation only.

## Local build and test installation

Run `Test-Dome3D.cmd` to build and check without installing. Run `Install-Dome3D.cmd` to test and install. Run `BuildRelease.cmd` to build the ZIP and manifest in the artifacts folder without installing or publishing.

Use a Windows .NET SDK that supports net8.0-windows with WPF. NuGet access is needed on first restore. Run the following in the solution directory.

```powershell
dotnet build .\Dome3D.sln -c Release --no-incremental
```

Extract the full archive into a fresh directory. Run **Install-Dome3D.cmd** outside imaging sessions. Once the build and WPF checks pass, the installer requests normal shutdown of a single N.I.N.A. instance. Answer any prompts in N.I.N.A. The installer waits up to two minutes and never forces a shutdown. It starts the same executable again after verification. If N.I.N.A. was closed, it uses an unambiguous default installation or a path supplied with `-NinaPath`. Use `-NoRestart` to skip automatic startup. The launcher uses a temporary execution policy for its PowerShell child process. The script backs up the installed folder under %LOCALAPPDATA%\Dome3D-Backups and deploys to %LOCALAPPDATA%\NINA\Plugins\3.0.0\Dome3D. It checks the assembly version, all ten OBJ files and both compass images. These resources must accompany the DLL.

The pier and dome share a fixed floor. Only a pier height of 0 uses the vertical profile offset. Polar altitude follows the site latitude or a manual value from 0 to 90 degrees.

[German installation and simulator test](INSTALLATION.txt) · [Change history](docs/Verlauf.md) · [Model sources and checks](docs/Models.md)

[Build, test and publish a new version](docs/Releasing.md)

## Credits and licensing

Thanks to **`@adler` and `@photon`** for the [multi-telescope and pier extensions](https://github.com/Adler6907/NINA-Dome3D/commit/034898b1550658a33b848249d41702345113c38b).

Dome3D builds on Drew McDermott’s Point3D plugin and the Green Swamp Server work by Rob Morgan. See [the upstream notes](UPSTREAM-README.md), source headers and [GNU GPL version 3](LICENSE). All telescope and mount meshes in this tree are generated from the source in this repository. No upstream OBJ models or compass images are included.

<!-- photon-screenshots -->

## Additional screenshots by Photon

### Roof telescope view

![Roof telescope view](https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/docs/showcase/roof-telescope-view.png)

### Roof cutaway

![Roof cutaway](https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/docs/showcase/roof-cutaway.png)

### Partly blocked telescope view

![Partly blocked telescope view](https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/docs/showcase/telescope-view-partly-blocked.png)

<!-- end-photon-screenshots -->
