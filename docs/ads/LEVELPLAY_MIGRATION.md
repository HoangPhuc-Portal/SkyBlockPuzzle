# LevelPlay migration verification

## Play Mode fix — latest behavior

The three reported missing-ad behaviors were traced to the disabled initialization gate, unavailable-ad status text, and Replay not calling interstitial. `simulateLevelPlayInEditor` now defaults true and uses the existing SDK Editor simulator under UNITY_EDITOR only. Android still requires the privacy gate and correctly configured test delivery; legacy Google test flags do not apply.

GameOver Replay now calls the existing interstitial API, waits for closure when ready, and restarts immediately when unavailable. Settings Replay is unchanged. Interstitial is preloaded after initialization and after closure. Continue keeps its existing reward-only revive behavior. A blocked initialization now reports the actual configuration problem instead of claiming initialization is in progress forever.

`levelplay-editor-flow.txt` records the passed SDK simulation Play Mode test: menu banner; banner hidden in gameplay; Continue closed-before-reward callback sequence; Replay waits for interstitial close; return to menu restores banner. This supersedes earlier statements that Replay has no ad trigger. Older offline regression results describe the previous Replay policy. No native network delivery was tested. The earlier APK predates this Play Mode/Replay fix and must be rebuilt before testing the new behavior on Android.

## Configuration

Select `Assets/_Project/Resources/AdsConfiguration.asset` in the Inspector.
Android LevelPlay App Key, Banner, Rewarded and Interstitial IDs are already populated by the project owner. They have not been validated against the dashboard. Rewarded placement is optional; blank uses the SDK default placement.

`levelPlayPrivacyIntegrationReady` remains false. This is an integration gate, not consent. Do not enable it until the child-directed setup, privacy disclosures and test-device configuration have been reviewed. The old `useTestAds`/`productionApproved` fields apply only to legacy Google ID helpers; they do NOT enable LevelPlay test ads.

## Networks

- Unity package: com.unity.services.levelplay 9.6.0.
- Native LevelPlay: 9.8.0; installed catalog allows native [9.5.0,10.0) for this package.
- Unity Ads adapter bundle 5.17.0.0, Android adapter 5.16.0, catalog network SDK 4.21.0.
- Added official AdMob adapter bundle 5.18.0.0, Android adapter 5.9.0. Its XML requests Google Ads 25.3.0. EDM4U selects existing 25.4.0 from Google Mobile Ads plugin and comments out the lower duplicate dependency.
- Newest AdMob catalog entries use another SDK branch (1.x); these were deliberately not installed alongside the existing 25.x Google wrapper.
- Google Mobile Ads wrapper, native dependency declarations, Android App ID manifest and UMP remain installed. AdsManager no longer initializes/loads/shows Google ads directly. UMP continues to handle the privacy form availability flow.

## Reward lifecycle

Display closure and reward completion are separate signals. Closure immediately releases gameplay navigation; it never grants a reward. A single closed SDK object/request is retained for a late reward callback, independently of the next preloaded ad. Duplicate reward callbacks cannot grant twice. Starting another ad, changing scene, replay/reset or disabling the recipient invalidates the previous recipient. The retained object is destroyed on replacement or manager teardown. Failure/watchdog never grants a reward.

The existing `AdMobRewardedProvider` class name and .meta remain for scene compatibility; it forwards only to AdsManager/LevelPlay. Replay rules, scoring and revive behavior are unchanged.

## Privacy and dashboard actions

Before initialization code applies COPPA=true, GDPR consent=false, CCPA opt-out=true, AdMob TFCD=true, TFUA=true, content rating G, and UMP under-age-of-consent=true. These flags do not replace legal review, parental-consent obligations or a compliant CMP configuration. UMP CanRequestAds does not establish consent for every mediated network.

Owner must verify child-directed classification in LevelPlay and Unity Ads dashboards, Google Play target audience/Families eligibility and permitted SDK versions, AdMob app approval, privacy messages/disclosures and applicable regions. Configure Unity Ads and AdMob as networks under LevelPlay with the correct app and network ad unit mappings. Installing an adapter is not account/network approval.

Register the Android test device and enable test delivery for each network using the LevelPlay dashboard/test suite before enabling initialization. No live ads have been requested during this work. No Android device was connected when checked with adb.

## Verification evidence

- `levelplay-request-checks.txt`: seven request/config tests in Unity Editor.
- `levelplay-gameplay-checks.txt`: existing Play Mode gameplay regression with simulated provider/network. Covers replay, Continue failed/earned, stale callbacks, score/record preservation, scene transitions and offline settings.
- Android Resolver generated one active Google 25.4.0 declaration and the two mediation adapters. This alone is not proof of a complete Android build or on-device integration.
- Unity AI service reports an unrelated NoSubscription error; no ads C# compilation errors were observed during these tests.

## Sources

## Resumed-session build verification — 2026-11-15

The interrupted Android build completed successfully. Unity Editor.log reports `Build Finished, Result: Success` and MCP Build reports Android success after 1855.2 seconds.

- Artifact: `Builds/LevelPlayValidation/SkyBlockPuzzle.apk`, development build, 114851777 bytes.
- SHA256: `218BE479C63B5AB00CD830C9C37DF1916E91AC2C82F795D6EE022D5B927D1C2B`.
- Generated unityLibrary/build.gradle contains LevelPlay 9.8.0, Unity Ads adapter 5.16.0, AdMob adapter 5.9.0 and one active Google Ads 25.4.0 declaration. Manifest merge and Android compilation/packaging completed as part of this build.
- On resume, Unity Console returned zero error entries and the seven request/config checks were rerun successfully. Git diff --check passed for changed ad code.
- This APK has the privacy integration gate disabled. It verifies packaging, NOT native SDK initialization, network fill, dashboard approval or on-device ad behavior. No connected Android device was available during the previous adb check.
- Existing owner-entered App Key and all three ad unit IDs were preserved. No Scene, Sprite, Board/Tray, Score/BEST or gameplay rule was edited in this resumed verification session.

## Official references

- https://docs.unity.com/en-us/grow/levelplay/sdk/unity/rewarded-ad-integration-package
- https://docs.unity.com/en-us/grow/levelplay/sdk/unity/networks/guides/google-admob
- https://docs.unity.com/en-us/grow/levelplay/platform/legal-resources/children-child-directed-apps
- Official adapter XML: https://s3.amazonaws.com/ssa.public/Dependencies-xmls/AdMob/5.18.0.0/ISAdMobAdapterDependencies.xml
