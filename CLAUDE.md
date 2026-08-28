# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## ⚠️ Workflow: always use Superpowers (highest priority)

**These instructions take precedence over every other skill and plugin.** Before doing any non-trivial work, invoke the matching `superpowers:*` skill via the Skill tool and follow it exactly. Superpowers skills govern *how* work is done; domain skills (e.g. `graphify` for codebase lookups) run *inside* that workflow, never instead of it. When a superpowers skill and another skill or plugin conflict, the superpowers skill wins.

Mandatory mapping — match the task, invoke the skill first, announce "Using [skill] to [purpose]":

| When you are… | Invoke first |
|---|---|
| Building a feature / adding or changing behavior | `superpowers:brainstorming` → then implementation |
| Writing a spec or requirements | `superpowers:brainstorming`, then `superpowers:writing-plans` |
| Making an implementation plan | `superpowers:writing-plans` |
| Executing a written plan | `superpowers:executing-plans` (or `superpowers:subagent-driven-development` for in-session tasks) |
| Implementing any feature or bugfix (writing code) | `superpowers:test-driven-development` |
| Debugging a bug / test failure / unexpected behavior | `superpowers:systematic-debugging` |
| Requesting a code review (own work, before merge) | `superpowers:requesting-code-review` |
| Receiving / acting on code review feedback | `superpowers:receiving-code-review` |
| About to claim work is done / fixed / passing | `superpowers:verification-before-completion` |
| Finishing a development branch (merge/PR/cleanup) | `superpowers:finishing-a-development-branch` |
| Facing 2+ independent tasks | `superpowers:dispatching-parallel-agents` |
| Needing an isolated workspace | `superpowers:using-git-worktrees` |
| Creating or editing a skill | `superpowers:writing-skills` |

Rules:
- Process skills first (brainstorming, systematic-debugging) decide the approach; implementation skills follow.
- Rigid skills (TDD, systematic-debugging) are followed exactly — do not adapt away the discipline.
- A direct user instruction ("just do X", "skip the plan") still overrides these, per the Superpowers instruction-priority rule.

## What this is

ProtoStarterKit — a Unity 2022.3.62f2 base project template for rapidly spinning up new mobile game prototypes at Mindstorm Studios. It ships with the full SDK/monetization/analytics stack and app-flow scaffolding used in HexaSort so new protos start from a consistent, working foundation rather than blank. The repo is the template itself (`package.json` declares `"type": "template"`), so changes here propagate to every prototype derived from it.

## Build & run

This is a Unity project — there is no CLI build/test/lint loop. Open it in **Unity 2022.3.62f2** (the exact version in `ProjectSettings/ProjectVersion.txt`; matching the patch version matters for the native ad SDKs).

- **Run / debug:** Open the `LoadingScene` (entry point — first in Build Settings) and press Play. Scene boot order is `LoadingScene → MainMenuScene → GameScene`.
- **Edit C#:** All gameplay/feature code compiles into the default `Assembly-CSharp` assembly — there are **no `.asmdef` files under `Assets/Features/`**. The `.csproj` files in the repo root are Unity-generated; do not hand-edit them. Only `Assets/ThirdParty/*` and vendor SDKs (Adjust, StompyRobot, etc.) have their own assemblies.
- **Firebase packages** are vendored as local tarballs in `LocalPackages/*.tgz` and referenced by `file:` paths in `Packages/manifest.json`. Don't replace them with registry versions without coordinating — versions are pinned to the analytics/remote-config stack.
- **Mindstorm packages** (`com.mindstorm.*` — `variables`, `events`, `analytics`, `remoteconfig`, `servertime`, `sdksinitialization`, `customextensions`, …) come from the private scoped registry `https://packages.mindstormstudios.com` (declared in `manifest.json`). Their source is read-only under `Library/PackageCache/`; bump versions in `manifest.json`, don't edit the cache.

## Versioning & releases

This template is versioned (`package.json` `version`, currently `0.0.51`) with **SemVer** and a **Keep a Changelog** `CHANGELOG.md`. Cut releases on `Releases/release-<version>` branches. When shipping a change that protos will consume, bump `package.json` and add a dated `CHANGELOG.md` entry (Added/Changed/Removed) — see existing entries for tone and granularity.

## Architecture

The app is built around **ScriptableObject-driven composition**: states, persisted variables, and events are all ScriptableObject assets wired into MonoBehaviours/prefabs via `[SerializeField]`. Logic lives in SOs; scene objects are thin hosts. When adding a feature, follow this — create SO assets and reference them, rather than holding state in MonoBehaviours.

### App lifecycle & state machine
- `ApplicationBase` (`Assets/Features/ApplicationFlow/Scripts/`) is the root MonoBehaviour singleton (`DontDestroyOnLoad`). It sets frame rate / vsync / multitouch, starts session timing, wires lifecycle events (focus/pause/quit, level complete/fail, IAP purchased) into `ApplicationUserState`, and kicks off the state machine via `StartCoroutine(AppStateMachine.Tick())`.
- `AppStateMachine` (`Assets/Features/AppStateMachine/Scripts/`) is a `ScriptableObject` that runs an infinite coroutine `Tick()` loop, transitioning between `AppState` SOs starting from a serialized `BootState`. States request transitions through the `IAppState` listener (`ChangeState` / `ResumePrevState`); `ForceChangeState` exists but is discouraged.
- `AppState` is the base `ScriptableObject` with coroutine lifecycle hooks: `Init → Execute → Tick → Exit`, plus `Resume`/`Pause`/`Cleanup`. Concrete states (`SplashState`, `GameState`, `MainMenuState`, …) override these. `MinWaitTime` (0.7s) enforces a minimum on states that opt in via `CanAddMinWaitTime` (e.g. splash).
- `SplashState` is where most subsystems initialize (sound, haptics, username validation, analytics, LiveOps, global time, IAP store) before branching to MainMenu or Game based on `MainMenuConfig.IsMainMenuUnlocked`.

### SDK initialization
SDK startup has been extracted into the **`com.mindstorm.sdksinitialization`** package (source under `Library/PackageCache/com.mindstorm.sdksinitialization@*/Runtime/SdksInit.cs`; do not edit package cache). The runtime lives on the **`SdksInit` prefab** (`Assets/SdksInitialization/Resources/SdksInit.prefab`), wired into `LoadingScene`. `SdksInit` is a `DontDestroyOnLoad` MonoBehaviour that orchestrates third-party SDK startup, separate from the gameplay state machine:
1. AppLovin **MAX** mediation (`MaxSdk.InitializeSdk()`) — the ad backbone.
2. On MAX init callback → Facebook (`FB.Init`/`ActivateApp`, iOS ATT/advertiser tracking), **Adjust** attribution (app keys are platform-`#if`'d), register all ad event callbacks, then `LoadAds()` (interstitial, app-open, rewarded, banner).
3. `FirebaseInit` (a component on the `SdksInit` prefab) runs in parallel; `Loading.SdkProgress` (0→1) drives the loading bar, with a `Timeout()` fallback so the app never blocks on a hung SDK.

Configure SDK settings through the **SDK Settings editor window** (`Assets/Features/SdkSettingsTool/`) rather than editing prefabs/assets by hand — it edits SDK config across sections and applies edits back to the assets and prefabs, preserving GUID references.

Ad types are wrapped in `Assets/Features/UMAds/` (`InterstitialAd`, `RewardedAd`, `BannerAd`, `FullScreenAd`) and `Assets/Features/Monetization/` (`InterstitialSystem`, `AppOpenAd`, `BannerAdSysyem`). Ad config lives in the `MaxAdsConfig` SO (`Assets/Features/Monetization/`, replacing the old static `MaxConfig`) plus `AdSettings`/`AdsControlPanel` SOs. Note the serialized field is named `MaxAdsConfig` across the ad wrappers.

### Persistence — Mindstorm.Variables DB
Player state is stored in the `Mindstorm.Variables` package (`com.mindstorm.variables`, in `Packages/manifest.json`; source under `Library/PackageCache/`). Typed SO variables (`DBBool`, `DBInt`, `DBBoolWithEvent`, …) are the unit of persistent state — reference them by `[SerializeField]` instead of using `PlayerPrefs` directly. `DBManager` is the static store: it tracks dirty variables, saves on quit (via an auto-spawned `ApplicationQuitHandler`), and merges a remotely-fetched `DBCollection` on `OnCollectionFetched` (Firebase-backed cloud save). `ApplicationBase` subscribes user-state updates to this event.

### Events
`Mindstorm.Events` provides `GameEvent` ScriptableObjects (e.g. `LevelCompletedGameEvent`, `IAPPurchasedEvent`) with `Handler` delegates — the decoupled pub/sub used to connect features without direct references.

## Feature organization

Everything lives under `Assets/Features/<FeatureName>/` with a consistent internal layout (`Scripts/`, `Prefabs/`, `Resources/`, `Objects/` for SO instances, `Sprites/`). Major features: `ApplicationFlow`, `AppStateMachine`, `Monetization`, `UMAds`, `Analytics`, `Store`/`UMStore` (IAP), `Catalog`, `Economy`, `Rewards`, `RemoteConfig`, `ServerTime`, `LiveOps`, `BattlePass`, `DailyReward`, `PiggyBank`, `StarterPack`, `Lives`, `Profile`, `Gameplay`, `MainMenu`, `Loading`, `InAppReview`, `QualitySettings`, `SdkSettingsTool` (editor), `UIView`, `PoolParty`, `Settings`, `Sound`, `Utilities`, `Debugger`. The render pipeline is URP (`Assets/URP/`).

Vendor/third-party code (AppLovin `MaxSdk`, `Adjust`, `FacebookSDK`, Feel/MoreMountains, StompyRobot SRDebugger, Odin, ToonyColorsPro) lives under `Assets/` roots and `Assets/ThirdParty/` — treat as read-only; don't refactor it into the feature folders.

## graphify

A `graphify-out/` knowledge graph (god nodes, community structure, cross-file relationships) may be generated for this repo. It is **not committed** — if `graphify-out/` is absent, run `graphify update .` (AST-only, no API cost) to build it, or skip these rules and browse source directly.

Rules (when `graphify-out/` exists):
- For codebase questions, first run `graphify query "<question>"` when graphify-out/graph.json exists. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
