# Geometric assets and verification

The original Dome3D equipment meshes are distributed under the project’s GPL v3 licence. Their editable source is [generate_equipment.py](../tools/generate_equipment.py). It uses the Python standard library and does not import any upstream mesh, manufacturer CAD, image, font or texture. The ten generated files are plain OBJ triangle meshes with explicit normals in millimetres. Regeneration is optional.

| File | Role | Reference geometry |
| --- | --- | --- |
| Default.obj | Compact open telescope | 500 × 196 mm |
| Reflector.obj | Newtonian with radial camera | 880 × 250 mm |
| Refractor.obj | Refractor with dew shield and rings | 620 × 120 mm |
| RitcheyChretien.obj | Closed RC with secondary and spider | 630 × 224 mm |
| RitcheyChretienTruss.obj | Eight-strut RC, extended primary housing and central baffle | 810 × 336 mm |
| SchmidtCassegrain.obj | Corrector and central obstruction | 540 × 250 mm |
| Pier.obj | White tapered octagon, round lower front and rounded-square upper rear recesses, four supports and plate | 1000 mm high |
| MountBase.obj | Base, fork cheeks and latitude trunnions | Adjustable vertical rise |
| Polar.obj | Polar-axis body and motor housing | Aligned with site tilt |
| Drive.obj | DEC drive body, shaft, twin counterweights, joint and saddle | Separate RA and DEC transforms |

Telescope dimensions describe the nominal length and outside diameter, excluding attached equipment. These are illustrative proportions. The RC shell preserves the earlier visual dimensions. A P300 technical sheet from euro EMC informed the taper, four-point top, 72 mm stack and 290 mm plate. The 300 and 500 mm widths approximate equivalent diameters quoted in that sheet. Opening sizes and heights are visual estimates from the photograph and elevation drawing, arranged on opposite faces. The mount is a simplified German equatorial design inspired by the 10Micron GM2000. It uses no manufacturer logos. These references imply no affiliation or endorsement. The estimate of 330 mm from plate to axis intersection should be replaced with a measured value if available.

The geometry in each file is local to its motion group. Negative Y is the optical direction at zero rotation. Group names encode motion and finish. The loader reads an extra comment with format version 2 and optional nominal dimensions. Mixing old and new models is unsupported. The tube and pier have separate profile colours. Pier paint affects Body_White, Foot_White and Cap_White. The metal plate and fasteners keep their own finishes. Metallic details and optical surfaces have separate materials. The stand has no tracking rotation. The drive follows RA. The saddle, telescope and imaging train follow both axes. Tilt applies to both rotating assemblies and the fixed polar housing.

The Newtonian uses 21,004 triangles. The Focus group contains the focuser base and secondary mirror. It scales with the tube, while the Train group retains its separate camera dimensions. Both turn about the local optical axis after scaling. The piggyback angle then rotates the complete instrument and its supports about the carrier axis. The optical pupil and tube gap estimate use the same rotation. From the rear looking along −Y with the saddle below, +Z is up and −X is right.

The truss housing includes the rims. In the 810 mm reference tube it occupies 294 mm (36.3%, previously 147 mm). This visual estimate is not an Alluna factory measurement. The front rim and rear truss joints move together. The eight rods, sleeves, rails, mirrors, camera, saddle and original nominal dimensions retain their roles. The mesh contains 25,048 triangles in 13 groups.

For the round dome, the local coordinate across the slit is x = R sin(u). Each longitudinal slice has radius R cos(u). The front stop is v = asin(h / (R cos(u))) for rise h. The rim therefore lies in the plane z = wall + h. Only the front is raised. The rear remains at v = 90° + the requested zenith extension. A symbolic half-open shutter uses the midpoint of these two angles for every slice. The whole slotted shell rotates with the azimuth.

## Multi-telescope and pier geometry

A common plate is 60 mm thick and 306 mm deep. Each saddle adds 21 mm. Side-by-side distances replace the lateral display offset only. The optional upper saddle follows the host tube’s shift. A 245 mm reference train can be shortened or extended. The gap estimate uses the transverse tube envelopes, including rings, and ignores camera assemblies, focusers and longitudinal separation. A negative value warns of potential overlap.

Both pier sections use the same normalized source coordinates. Each lower vertex is projected onto the floor before interpolation to the upper mitre. Limiting the footprint depth at high tilts leaves the contact plane unchanged. In a straight setup the profile locates the pier centre. For a bent pier it locates the RA/DEC intersection.

The dome and the roll-off roof are not OBJ files. [DomeScene.cs](../Dome3D/Models/DomeScene.cs) and [RoofScene.cs](../Dome3D/Models/RoofScene.cs) build them from the settings.

## Reproducible checks

Run in the solution directory using Python 3.9 or later.

```powershell
python -B tools/generate_equipment.py
python -B tools/check_equipment.py
python -B tools/check_release.py
```

The second command checks the exact file set, header dimensions, triangle indices, nonzero areas, duplicate triangles, normal directions, camera length, pier dimensions, scaling calculations, XAML well-formedness and translation rows.

The last command checks the manifest, local image paths, all 36 language variants and 60 reference cases for contact with the floor. The production WPF tests exercise the rendered shaft on both sides of the footing.

The offline settings view reuses the Helix control, DomeScene, EquipmentScene and CompassDisc. Its camera is local. The simulated axis angles are −52° and 45° before orientation offsets. The polar angle follows the site latitude. The initial dome azimuth is 48° and the simulated slit is open. If the profile has no usable radius the example view uses 1400 mm. It does not change the stored calibration.

The numerical slit tests also run with check_equipment.py. The optional Windows test below uses the production OBJ reader, geometry code and numeric controls. It briefly opens a WPF window and checks colour changes, the circular compass, slider synchronisation, profile reload, preview layers, camera fitting and responsive layout without starting N.I.N.A. or communicating with equipment.

```powershell
dotnet run --project tools/EquipmentCheck/EquipmentCheck.csproj -c Release
```

For release testing, use a simulator profile for both sides of the pier, both hemispheres, all model choices, dome disconnect, profile changes and shutter transitions. Inspect warnings about dependencies and validate the clean install before distributing compiled files. Keep source, licence, upstream credits and the applicable third-party notices with a distribution. The local development output folder is not a curated public binary release.

The two original Dome3D compass textures from 0.0.3.9 are retained with their generator. Regenerating them separately uses Pillow and the DejaVu Sans fonts installed at the paths in the script. No font files are bundled. The original Dome3D logo is unchanged.
