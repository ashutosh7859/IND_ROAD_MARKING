# IND Road Marking Recovery Archive

This repository is a forensic recovery snapshot for the Civil 3D road marking plugin bundle.

## Contents

- `PackageContents.xml`: AutoCAD/Civil 3D bundle manifest.
- `Contents/C3DRoadMarkings.dll`: deployed plugin assembly, version `1.0.0.0`.
- `Contents/RMBlocks`: deployed DWG block assets found beside the DLL.
- `UI/c3d_indck.cuix`: deployed ribbon/CUIX integration.
- `RECOV/C3DRoadMarkings_dotPeek`: dotPeek-exported source, XAML, resources, generated project files, PDB, and recovered build artifacts.
- `RECOV/PDB`: additional recovered PDB artifact.

## Reconstruction Notes

Treat the deployed binary, bundle manifest, CUIX, resources, DWG assets, and PDB paths as primary evidence.

Treat the dotPeek-generated `.sln` and `.csproj` as clues only. They may not match the original project metadata exactly.

Strong current inferences:

- Target framework: `.NET Framework 4.8`.
- Project kind: classic C# class library with WPF UI and AutoCAD command entry points.
- AutoCAD API references: `accoremgd` and `AcdbMgd`, version `24.0.0.0`.
- Primary compatibility target: Civil 3D / AutoCAD 2021 API generation, with CUIX evidence of later editing around the 2022 generation.
- CPU target: AnyCPU IL, loaded by Civil 3D.

Do not modernize or repair the decompiled source before first reconstructing a compiling project that matches these artifacts as closely as possible.
