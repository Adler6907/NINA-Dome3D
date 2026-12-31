# Dome3D

Dome3D is designed as a full replacement for the Point3D imaging panel. You can use it without a dome, or show a roll-off roof instead. Customize tube dimensions, camera diameter, pier geometry and polar altitude, then preview your setup without connecting equipment.

[Point3D](https://github.com/FlyingKiwis/Nina.Point3D) and Dome3D have separate plugin IDs and settings. Based on Point3D by Drew McDermott and Green Swamp Server by Rob Morgan. Developed with AI assistance.

## Showcase

### Imaging panel

![Live telescope and dome](docs/showcase/Imaging.png)

### Settings and offline preview

![Equipment configuration](docs/showcase/Settings.png)

Opening is amber, closing is green. Flashing red signals an error or unknown state. The half-open position is symbolic. Always check actual clearance and device status.

**1.1.0.0 · Windows · N.I.N.A. · Andreas Schminder @adler_69**

Open the Dome3D panel in Imaging. Drag to orbit and use the mouse wheel to zoom. The telescope follows mount telemetry. Connecting a dome adds the enclosure, azimuth and shutter state. The half-open shutter indicates movement or an unknown state rather than a measured travel distance.

This is a visual aid. Never infer mechanical clearance or safe operation from the scene. The plugin sends no equipment commands.

## Offline preview

Open **Plugins → Dome3D → Settings** without connecting any device. Expand the model, side-by-side, piggyback, pier, dome, roll-off roof, orientation or display section. The 3D view uses the same scene builders and viewport as Imaging. The left column scrolls independently. In a narrow settings area the preview moves above the controls.

Valid drafts are previewed while dragging or typing. The original profile bindings still own commits. The camera, dome visibility, simulated azimuth and shutter selector in the preview are temporary. Orbit and zoom as in Imaging. **Reset view** restores automatic framing. The preview always shows a simulated telescope pose. It never follows live pointing or sends hardware commands.

The active profile supplies site latitude, dome radius, offsets and mount geometry. A missing or invalid radius falls back to 1400 mm with a default indicator. An invalid slit width shows a warning and a substitute opening in the preview. These display values are never written back. An open shutter hides its panel, so choose **Closed** to inspect shutter opacity.

## Plugin settings

Use a slider or type the exact value in the adjacent box. Press Enter or Tab to apply an edit, or Esc to restore the saved value. The field follows the thumb during a drag. Releasing it saves the value once. A decimal point or comma is accepted without digit grouping. The leftmost stop for pier height and base width sets 0 for automatic sizing.

Choose a pier preset, enter a six-digit RGB code or click the colour swatch. Each N.I.N.A. profile has its own pier colour, initially `#E8EBEE`. The top plate, fittings, camera and telescope keep their own finishes. The compass uses a circular surface aligned with the azimuth markings.

## Equipment

The optics menu offers a generic telescope, Newtonian reflector, refractor, closed-tube Ritchey-Chrétien, truss Ritchey-Chrétien and Schmidt-Cassegrain. The instrument colour follows your N.I.N.A. profile. A separate focuser and cooled camera follow the end of the tube or the Newtonian side port.

| Setting in mm | Default | Meaning |
| --- | ---: | --- |
| Tube length and diameter | 0 | Use the model dimensions. Length excludes the imaging train. |
| Shift on saddle | 0 | Moves the telescope along the saddle (−1000 to 1000 mm). Positive is towards the front. |
| Image train length | 245 | Tube end to the back of the camera, with focuser, filter wheel and adapters (100–2000 mm). A longer train extends the drawtube. The camera keeps its size. |
| Pier height | 1000 | Floor to top of plate including the 72 mm levelling assembly. Use 0 for automatic sizing. |
| Upper width | 300 | Nominal flat-to-flat size of the octagonal body. The circular top plate is 290 mm at this setting. |
| Base width | 0 | Compute the taper. About 500 mm for the default pier. A positive width overrides the calculation. |
| Plate to axis intersection | 330 | Estimated vertical rise. Set the measured height for your own installation. |
| Round pier | off | Circular instead of octagonal sections, for the straight and the bent pier. Widths are diameters. The access openings are omitted. |
| Bent pier | off | Replace the straight pier by a leaning column with an upper arm at a right angle. |
| Arm length | 600 | Bent pier only. Bend to mount flange, along the polar axis (300–3000 mm). |
| Arm width at mount | 240 | Bent pier only. The arm tapers from the upper width at the bend to this width (160–600 mm). |
| Camera body diameter | 110 | Scales the transverse dimensions of the imaging train without lengthening it. |

The connected dome profile supplies the horizontal pier placement, pivot height and GEM axis offset for visualization. The local polar-axis displacement is compensated so that zero horizontal offsets centre the pier on the compass at any polar altitude. The dome, compass and grid always share Z=0. An explicit pier height always takes precedence. Only height 0 enables automatic sizing from wall height plus vertical offset minus mount rise (limited to 300–5000 mm); without valid calibration automatic height uses 1000 mm. In manual mode the displayed pivot height is pier height plus mount rise, so it may differ from the NINA vertical offset. Telescope dimensions remain available offline.

Existing profile keys and the plugin identifier are preserved. If you previously compensated for an attached camera in your tube length, enter just the length of the tube or reset that value to 0.

### Side-by-side telescopes

Open **Side-by-side telescopes** in the settings and tick the option to show a second telescope, for example an RC and an APO, on a common plate. It is off by default. The second telescope has its own optical design, colour, tube length, tube diameter, camera diameter, shift on the saddle and image train length. The model section still describes the main telescope.

| Setting in mm | Default | Meaning |
| --- | ---: | --- |
| Main telescope from DEC axis | 150 | DEC axis to the centre of the main tube (0–2000 mm). |
| Second telescope from DEC axis | 270 | DEC axis to the centre of the second tube, on the opposite side (0–2000 mm). |

Seen from the cameras with the plate below, the main telescope is on the left and the second on the right. **Swap sides** exchanges them. Both saddles stand on the same plane, so tubes of different diameters have their axes at different heights. The GEM axis length of the N.I.N.A. profile, if set, locates the axis of the main telescope and includes the plate. The two distances replace the lateral offset of the profile in the display only. Dome slaving in N.I.N.A. keeps using its own values.

The preview shows the gap between the two drawn tubes and flags an overlap. It includes the rings and dew shield of the model, which add to the entered tube diameter, but not cameras and focusers. It is an estimate, not a clearance check. The plate has a fixed depth of 306 mm and thickness of 60 mm, and its width follows the two distances.

### Piggyback telescope

Open **Piggyback telescope** and tick the option to carry another telescope on top of the main one, for example a guide scope. It is off by default and works with a single telescope or a side-by-side setup. With side-by-side telescopes, **On the second telescope** puts it on the other tube instead. It has its own optical design, colour, tube length, tube diameter, camera diameter, shift and image train length.

It sits on a saddle that clears the rings and rails of the telescope below and moves with it. The shift is relative to that telescope. The camera of a Newtonian points in the same direction, so shift the piggyback telescope back to clear it. The gap in the preview also covers the piggyback telescope and the tube next to it.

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

The preview and the status line show the clear opening in millimetres and as a share of the building length. It is the travel minus the overhang, because the rear overhang still covers the interior at first. It does not consider the height of the telescope or the roof passing over it.

The building is centred on the compass, and the horizontal profile offsets move the telescope inside it. The wall height of the building replaces the dome wall height in the pier calculation. The roof has its own colour. Wall colour and all opacities are shared with the dome section, and the dome opacity applies to the roof.

### Bent pier

The two sections always form a right angle. The upper arm lies on the polar axis, so the lower column leans from the vertical by the same angle. That angle is always the polar altitude used by the mount: the absolute site latitude or the manual value, plus the Z offset. The arm points towards the elevated pole in both hemispheres. The mount bolts directly to the arm, so the base plate and fork are not shown.

With this option, pier height is measured along the leaning column from the floor to the bend (between centre lines), upper width is the width at the bend, base width 0 keeps that width down to the floor, and plate to axis intersection is measured from the flange along the polar axis. The axis intersection is therefore at *pier height × cos(polar altitude) + (arm length + plate to axis intersection) × sin(polar altitude)*. The settings preview shows the result. With pier height 0 the column length is calculated so that the intersection matches the profile (limited to 300–5000 mm).

The horizontal profile offsets locate the axis intersection, not the column. The foot of the column stands *(arm length + plate to axis intersection) × cos(polar altitude) − pier height × sin(polar altitude)* behind it. A negative value is in front, towards the pole. This pier type is not meaningful close to the poles, where the column would lie flat.

## Local build and test installation

Use a Windows .NET SDK that supports net8.0-windows with WPF. NuGet access is needed on first restore. Run the following in the solution directory.

```powershell
dotnet build .\Dome3D.sln -c Release --no-incremental
```

To install the local test build, close N.I.N.A., extract the full archive into a new directory and review the included installer. Run **Install-Dome3D.cmd**. The launcher uses a temporary execution policy for its PowerShell child process. The script backs up the installed folder under %LOCALAPPDATA%\Dome3D-Backups and deploys to %LOCALAPPDATA%\NINA\Plugins\3.0.0\Dome3D. It checks the assembly version, all ten OBJ files and both compass images. These resources must accompany the DLL.

The pier and dome share a fixed floor. Only a pier height of 0 uses the vertical profile offset. Polar altitude follows the site latitude or a manual value from 0 to 90 degrees.

[German installation and simulator test](INSTALLATION.txt) · [Change history](docs/Verlauf.md) · [Model sources and checks](docs/Models.md)

## Credits and licensing

Dome3D builds on Drew McDermott’s Point3D plugin and the Green Swamp Server work by Rob Morgan. See [the upstream notes](UPSTREAM-README.md), source headers and [GNU GPL version 3](LICENSE). All telescope and mount meshes in this tree are generated from the source in this repository. No upstream OBJ models or compass images are included.
