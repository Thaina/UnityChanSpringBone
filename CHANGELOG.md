# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [1.1.1] - 2026-12-10

### Added
- `VRMConverter`: converts spring bones to VRM 0.x (`com.vrmc.univrm`) or VRM 1.0 (`com.vrmc.vrm`) spring bones.
  Only compiled when one of those packages is installed.
  - Menu `Tools/Spring Bones/Convert Selected To VRM ...` for scene objects and prefab assets.
  - `SpringBoneSetupAsset`: a setup stored by bone name, re-applied with `SpringBoneSetupApplier` to skeletons rebuilt at runtime.
  - `LegacySpringSetup.Readers` lets other spring bone systems feed the converter.

### Changed
- Minimum Unity version is 2021.3.

## [1.1.0] - 2019-10-31
*This is the first version of UnityChan Spring Bone in the package form.*

### Changed
- Directory Structure changed in package form.

### Fixed

## [1.0.0] - 2018-05-09
- Initinal Release
