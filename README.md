# Tiny Empire: Little City, Big Chaos

Unity/C# Android city-builder prototype. Offline-first; no network or third-party assets required. The current build is a **playable vertical slice**, not a finished commercial release.

## What's implemented
- Isometric camera and procedurally generated low-poly-style island/grid (built from Unity primitives; no art assets required).
- Tap-to-build homes, shops, and parks with costs and passive income.
- Citizens wander around the city.
- Timed Tourist Rush event grants a coin bonus and adds visitors.
- Local JSON save/load at `Application.persistentDataPath/tiny_empire_save.json`.
- Android build workflow in GitHub Actions (requires Unity licensing secrets).

## Known limitations — not yet a store-ready product
- No MP4 export yet. The event/replay feature is represented only by the live event; runtime video export needs a separately implemented and device-tested Android recording pipeline.
- No pathfinding, missions, tutorial progression, audio, localization, accessibility pass, monetization, analytics, or content balancing.
- Visuals are primitive-generated placeholders, not final polished low-poly art.
- The source has not been compiled or device-tested in this delivery environment. Treat the first Unity build as a verification step, not a guaranteed successful build.

## Open in Unity
1. Install Unity Hub and **Unity 6 (6000.0.40f1)** with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Open this folder as a project in Unity Hub.
3. Wait for import/compilation. In Unity choose **Tiny Empire → Create Playable Scene**. This creates `Assets/TinyEmpire/Scenes/Main.unity` and sets it as the startup scene.
4. Press Play in the Editor. Test build placement, income, Tourist Rush, and save/reload.
5. For a local APK: File → Build Profiles (or Build Settings) → Android, select the generated scene, configure package `com.tinyempire.littlecity`, then Build.

## Build APK from GitHub Actions
1. Create a GitHub repository and upload/push all files from this folder.
2. In repository Settings → Secrets and variables → Actions, add `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` as required by the GameCI licensing setup for your Unity license. Do not commit credentials or keystores.
3. Push to `main` or run Actions → **Build Android APK** → Run workflow.
4. Download the `TinyEmpire-Android-APK` artifact from the completed workflow run.
5. If the build fails, inspect the Unity compilation/build log and fix the first error before retrying.

## Project layout
- `Assets/TinyEmpire/Scripts/TinyEmpireGame.cs` — playable vertical slice and generated world.
- `Assets/Editor/TinyEmpireSetup.cs` — menu command that creates the playable scene.
- `Assets/Editor/TinyEmpireBuild.cs` — CI build entry point.
- `Assets/TinyEmpire/Scripts/` — earlier modular starter systems retained for further refactoring.
- `.github/workflows/android-build.yml` — automated Android build.
- `Docs/` — test plan and release checklist.

## Suggested release gates
- [ ] Unity opens/imports without compiler errors.
- [ ] Play Mode smoke test passes.
- [ ] Save survives app restart and malformed saves fail safely.
- [ ] Test on at least one ARM64 Android device and one different screen aspect ratio.
- [ ] Profile frame rate/memory on target devices.
- [ ] Implement and test MP4 export, including permissions/storage behavior, before advertising social video export.
- [ ] Set final app icon, screenshots, privacy policy, store listing, signed release build, and current Google Play target API.
