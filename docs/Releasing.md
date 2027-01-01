# Publishing Dome3D

The public release tag, asset name, package validation and installer use the four-component version from `manifest.template.json`. The plugin ID belongs to existing profiles and stays the same. Never repurpose a published tag.

## Build the current version locally

On Windows, run `BuildRelease.cmd` from the extracted source tree. It runs the Windows build and checks, collects the plugin files, dependency licence and both change histories, then creates the release ZIP and matching manifest in `artifacts`. It does not publish or install the plugin. Move an existing artifacts directory aside before building again.

## Prepare a later update

1. Start with a clean branch based on the latest `main`. Review merged changes.
2. Run `python tools/set_version.py 1.1.0.0` with the intended higher version. This updates active assembly, package and documentation references. It makes no Git changes outside the working files.
3. Edit the release summary in `CHANGELOG.md` and add the version to `docs/Verlauf.md`. Update the README, the German installation guide, the translated plugin guide and the screenshot captions to match the actual features. Keep the two descriptions in the manifest and assembly metadata in sync.
4. Run `python -B tools/check_equipment.py` and `python -B tools/check_release.py`. On Windows run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\BuildRelease.ps1` from the repository root in a clean checkout. This runs the WPF tests and writes the installation ZIP and manifest to `artifacts`. If this directory contains an earlier build, move it first.
5. Check the update with the simulator as described in [INSTALLATION.txt](../INSTALLATION.txt). Review the changes, commit them and merge into `main`. A merge alone never publishes anything.

## GitHub Actions

Under **Actions → Dome3D Windows build → Run workflow**, select the reviewed branch. Leave the release tag blank to produce test artifacts. To publish from `main`, enter the exact tag for the new version, such as `v1.1.0.0`. The workflow builds and tests the source, checks for a newer main commit and refuses to replace an existing tag. It uploads the original ZIP and matching manifest. The Actions artifact wrapper is not the N.I.N.A. installer.

The one-off Windows update package for 1.0.1.0 has its own `Publish.cmd` and source checksums. Use this workflow for subsequent updates. Never run both methods to publish the same version.

## N.I.N.A. catalogue

Use the generated `manifest.json` associated with the exact public ZIP. Repackaging or rebuilding changes its checksum. Download both assets from the release, check the hash and follow the current [N.I.N.A. plugin manifest repository instructions](https://github.com/isbeorn/nina.plugin.manifests). Publication on GitHub alone does not submit a catalogue entry.
