## 1.2.0.2

- Fix standalone HelixToolkit assembly resolution for WPF views without Point3D.
- Retain compass PNG file-lock fix.
- Known migration limitation: direct updates from 1.2.0.0 fail in practical testing because the old version can hold compass PNGs open. Uninstall 1.2.0.0, restart N.I.N.A., install 1.2.0.2, and restart again. Fresh installation works. See the [one-time migration instructions](README.md#one-time-migration-from-1200).

## 1.2.0.1

- Fix #6: load compass PNGs into memory and release file handles for in-place plugin updates.

# Dome3D 1.2.0.0

Changes since 1.1.0.0, including the two local builds 1.1.0.1 and 1.1.0.2.

## Guide scope and Newtonian imaging train angles

- Set the mounting angle of the piggyback telescope on the main or second tube. The bracket and saddle move with the guide scope. Its optical axis stays parallel to the host. Telescope view and the estimated gap to the adjacent tube follow the new position.
- Each Newtonian has its own imaging train angle. The focuser, camera, base and diagonal mirror turn together while the tube and saddle stay fixed. Select Reflector to show the control on the main, second or piggyback telescope.
- Both controls accept 0–360° and save to the active profile. From behind the tube looking towards the opening with the saddle below, 0° is up, 90° right, 180° down and 270° left. Existing profiles start at 0°. The new labels, tooltips and in-plugin release description are available in all 36 locales.

## Showcase

- The first image shows the plugin settings and offline preview. The second shows four imaging panels with domes and roll-off roofs.

## Settings and navigation

- Returning from Imaging restores the open and closed state of all eight sections and both scroll offsets. The state is kept per loaded profile for the current N.I.N.A. session.
- Hover over controls, captions, sliders, number fields and colour swatches for measurement instructions, supported ranges, units and the meaning of automatic values. Disabled controls, the preview and the HSV, RGB and HEX editor also have help.
- New labels, tooltips and instructions follow all 36 supported locales. Long explanations wrap, and right-to-left languages use their own reading direction.

## Telescope view and compact panels

- The front transparency slider moved to the settings preview. It keeps its existing profile value and affects both 3D views.
- A double-click switches between 3D and telescope view in either window. Another double-click returns to the previous camera angle. Each window switches independently.
- Hide the telescope view switch in the display settings to remove its row in Imaging. Double-clicking still works. The status line remains independently selectable.
- Telescope view uses the available area and arranges several telescopes to suit the panel shape. The offline preview shares the rendering calculation with Imaging and uses simulated pointing, shutter state and profile optics.
- Live telescope view requires valid mount coordinates, enclosure data and geometry. If data is missing, the 3D scene remains visible without stale obstruction values.

## Geometry

- The horizontal slit bottom is adjustable in millimetres above the rotation ring. Zero preserves the original opening. The dome shell, shutter, preview and telescope obstruction calculation share this boundary. Impossible configurations are flagged. The roll-off roof is unaffected.
- The truss RC has a longer primary mirror housing, 294 mm instead of 147 mm on the 810 mm reference model. The outer dimensions, 25,048 triangles and 13 material groups are unchanged. The proportions are an approximation.

## Maintenance and installation

- The plugin list and detail header use the logo on the main branch so local builds can display it before a release tag exists. Version and packaging checks preserve the image URL.
- Removed the unused Hyperlink_RequestNavigate handler and Process.Start call from Options.xaml.cs following Stefan’s review.
- Moved compass material creation, hemisphere caching and notifications to the WPF dispatcher in DomeModelVM.cs. The polling thread passes the hemisphere as a value.
- The local installer builds and runs the Windows checks before requesting normal shutdown. It backs up the old folder, verifies both DLLs and all model and compass files, and restarts N.I.N.A. after success. No forced shutdown. A failed replacement triggers a recovery attempt.
- Expanded geometry, WPF, navigation and localization checks. The release builder includes both change histories and produces the N.I.N.A. manifest with the ZIP checksum.

# Dome3D 1.1.0.0

- Show a building with a roll-off roof instead of the dome. Set its size, wall height, roll direction and maximum opening. Choose a gable, tilted or flat roof and adjust the track with its outriggers.
- Shift the pier from the centre of the building, along and across the roll direction.
- See the clear opening in the offline preview and the status line.
- Open up the dome or roof like a section drawing with a slider in the Imaging panel. It fades from the front to the back, following your point of view.
- Switch on **Telescope view** in the Imaging panel to see how much of each mirror or lens the dome or roof covers, at the image centre and in the corners.
- Enter a negative opening beyond the zenith (−85 to 85°) for a dome shutter that stops before the zenith.
- Fixed for southern sites: the telescope was mirrored east to west against the dome and compass, on the wrong side of the pier. If you compensated for this with orientation corrections, reset them to 0 and check again.
- New settings in all 36 supported locales.

The dome remains the default. The roof follows the shutter state of a connected dome device and needs neither a dome radius nor an azimuth.

[Previous release 1.0.1.0](https://github.com/Adler6907/NINA-Dome3D/releases/tag/v1.0.1.0)
