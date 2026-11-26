# Android ads diagnosis — 2026-11-23

## Confirmed findings

- GamePlay's RewardedGameplay has references to Continue, RewardStatus, GameOverController and AdMobRewardedProvider. RewardStatus was serialized inactive. Writing its text did not activate it, hiding unavailable/offline feedback. Continue now activates this existing text before writing feedback.
- GameOver Replay calls AdsManager.ShowInterstitial(Restart). An unavailable ad deliberately resumes Replay immediately.
- The current configuration has privacy integration enabled by the owner and Android Development requests disabled. A Development APK built with these values is blocked. The previous validation Release APK was built with privacy disabled. These are explanations to check against the actual installed APK, not confirmed device failures.
- There is one first-party LevelPlay.Init call. No first-party MobileAds.Initialize or Advertisement.Initialize calls were found.
- Previous generated Android manifest contains INTERNET and ACCESS_NETWORK_STATE. Existing Gradle configuration selects AdMob adapter 5.20.0 with Next-Gen 1.7.0, Unity Ads adapter 5.16.0. These dependencies passed the previous Release build. Device SDK initialization remains unverified.

## Changes

- AdsConfiguration.cs and its Resources asset add enableDiagnostics. Enabled for this diagnostic task, including Release logs. This flag does not enable test ads or bypass privacy.
- AdsManager.cs logs configuration presence, build/platform gates, UMP completion, initialization, format loading, failures, readiness, fullscreen callbacks and scene transitions. No app keys, ad unit IDs or ad payloads are logged. Existing SDK error descriptions are included to diagnose network failures.
- RewardedGameplay.cs activates the existing status text and logs Continue attempts.
- GameOverController.cs logs Replay attempts.

## Verified this task

- Unity C# compilation completed.
- Eight existing AdMobChecks callback/ID checks passed.
- GamePlay was loaded into a temporary preview scene. With network disabled, invoking the real Continue handler activated previously hidden RewardStatus and displayed the offline message. The real scene was not saved by this test.
- Release mock methods remain disabled by compile guards.
- ADB returned no connected Android devices. No live ad requests or interactions were performed. Native ads on the reported phone remain NOT TESTED. No new APK was built in this task.

## Collect the device evidence

1. Configure the phone as a test device in LevelPlay and each network before testing ads. Keep the current LevelPlay IDs.
2. Keep enableDiagnostics enabled while collecting logs. For a Development APK, allowAndroidDevelopmentAdRequests must be enabled after test-device setup. Confirm privacy integration is configured before permitting SDK initialization.
3. Build a new APK with the existing package and signing key. Configuration changes do not update an already installed APK.
4. Enable USB debugging, connect the phone and authorize this computer on the phone. In a terminal with Android SDK platform-tools available, run `adb devices -l` and confirm the device is authorized.
5. Run `adb logcat -v threadtime Unity:I AndroidRuntime:E '*:S' > ads-android-log.txt`. Open MainMenu, wait for initialization/load, then exercise GameOver Continue and Replay with official test ads. Stop capture with Ctrl+C.
6. Filter the file for `[AdsManager]`. Preserve context around configuration, UMP, init and format errors. Redact unrelated private data before sharing logs.

Interpretation follows the first failed stage. A blocked platform gate requires checking build flags and the asset used in that APK. UMP failure requires the consent error and account configuration. Init failure requires the actual SDK reason. Successful init followed by load failures requires each network's error and Dashboard configuration. Banner loaded but no show requires checking the scene/menu gate. Do not infer an invalid ID or no-fill from a missing banner alone.

For the official Integration Test Suite, follow the installed LevelPlay version's Unity guide, enable it only in a dedicated test build, and launch after SDK init success. This task does not add automatic suite launch. Inspect Unity Ads and AdMob availability for each format and keep child-directed protections enabled.

https://docs.unity.com/en-us/grow/levelplay/sdk/unity/test-integration-index

After collecting the evidence, disable enableDiagnostics for the final release.
