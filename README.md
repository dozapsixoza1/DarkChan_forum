# ProjectStrike

Mobile FPS prototype built with Unity 2022.3 LTS.

## First playable milestone
This repository starts with the main lobby: a 3D sci-fi hangar, a stylized armed operator, animated environment details, responsive mobile-first menus, mode selection, settings panel, and a Play flow placeholder. Match gameplay is the next milestone.

## Build an Android APK
The project uses Unity 2022.3.20f1. GitHub Actions builds an APK when manually started from **Actions → Build Android APK → Run workflow**.

Add these repository Actions secrets first:
- `UNITY_LICENSE`: Unity Personal license file contents (ULF).
- `UNITY_EMAIL`: Unity account email.
- `UNITY_PASSWORD`: Unity account password.

The build is not automatic until a valid Unity license is configured. The workflow uploads the APK as an artifact.

## Open locally
Open this repository folder in Unity Hub using Unity 2022.3 LTS. The editor build script creates the Lobby scene and Android build settings.
