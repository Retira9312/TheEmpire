# Android release checklist

- Install Unity 6.0 with Android Build Support, SDK/NDK and OpenJDK through Unity Hub.
- Open project and create scene using **Tiny Empire → Create Playable Scene** (CI build method creates it automatically if absent).
- Confirm Player Settings: package `com.tinyempire.littlecity`, version `0.1.0`, minimum API 24. Verify target API against the current Google Play requirement at release time.
- Build a development APK and install it on a physical ARM64 device.
- Test touch input, HUD layout, performance, pause/resume, offline operation, and save/load.
- For Google Play, generate a signed Android App Bundle (AAB), use Play App Signing, and keep upload keystore/passwords outside source control.
- Do not publish until MP4 export is implemented if video export is advertised; it is not implemented in this prototype.
