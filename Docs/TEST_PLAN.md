# Test plan

## Editor smoke tests
1. Open project in the pinned Unity version; wait for imports and check Console for errors.
2. Run **Tiny Empire → Create Playable Scene**, press Play, and confirm the isometric grid and HUD appear.
3. Select Home, Shop, Park and tap empty tiles. Confirm costs are deducted and buildings appear.
4. Tap a tile that is occupied and confirm no duplicate building is created.
5. Wait 5 seconds and confirm coins increase by total building income.
6. Wait for Tourist Rush; confirm bonus coins, message, and extra citizens.
7. Press Save city, stop Play Mode, run again; confirm city and coin balance persist.

## Android tests
- Install and launch APK on a physical ARM64 device.
- Test different aspect ratios and tap targets; check HUD does not block the central grid.
- Background/resume and force-stop/relaunch; verify local save.
- Disable Wi-Fi/mobile data and verify core gameplay remains available.
- Test a clean install with no save and a corrupted save file.
- Observe CPU/GPU/memory and thermal behavior over a 10-minute session.

## Current limitations
No automated Unity Test Framework suite is included. This list is a manual test plan; passing it has not been claimed.
