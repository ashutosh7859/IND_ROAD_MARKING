# IND Road Marking (Civil 3D Plugin Bundle)

This repository contains the Civil 3D road marking plugin bundle, primarily stored as a forensic recovery snapshot.

## 📋 Overview

This project is a reconstruction of the **IND CK Road Markings** plugin for Civil 3D. It includes the original deployed artifacts and a decompiled source code reconstruction for maintenance and study.

## 📂 Project Structure

- **`Contents/`**: Contains the deployed plugin assembly (`C3DRoadMarkings.dll`) and DWG block assets.
- **`UI/`**: Contains the ribbon/CUIX integration files.
- **`RECOV/`**: Forensic recovery data, including:
  - `C3DRoadMarkings_dotPeek/`: Decompiled C# source code, XAML, and project files.
  - `PDB/`: Recovered debug symbols.
- **`PackageContents.xml`**: AutoCAD/Civil 3D bundle manifest.

## 🛠️ Technical Details

- **Target Framework**: .NET Framework 4.8
- **Primary Compatibility**: Civil 3D / AutoCAD 2021+
- **APIs Used**: AutoCAD `accoremgd`, `AcdbMgd`

## 📄 Documentation

For detailed information regarding the recovery process and reconstruction notes, please refer to:
👉 **[README_RECOVERY.md](README_RECOVERY.md)**

## ⚖️ License

*This project is a recovery of a plugin originally authored by Neilsoft Pvt. Ltd. Please consult the original licensing terms before redistribution.*
