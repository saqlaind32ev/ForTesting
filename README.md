# 🧩 ProtoStarterKit Template

A base Unity project template for rapidly spinning up new mobile game prototypes at
Mindstorm Studios. It ships with the full SDK, monetization, analytics, and app-flow
stack used in **HexaSort**, so new protos start from a consistent, working foundation
instead of a blank project.

> This repository **is** the template (`package.json` declares `"type": "template"`),
> so changes here propagate to every prototype derived from it.

## 🏗️ Purpose

The ProtoStarterKit provides a ready-to-use Unity foundation for new prototype
repositories. It ensures consistent SDK initialization, build flow, and debugging
setup — saving time and avoiding repetitive per-project setup.

## ✅ Requirements

- **Unity 2022.3.62f2** (exact patch version — matching it matters for the native ad SDKs).
- Platform: iOS / Android mobile builds.

## 🚀 Getting started

1. Open the project in **Unity 2022.3.62f2**.
2. Open `LoadingScene` (the entry point, first in Build Settings) and press **Play**.
   - Scene boot order: `LoadingScene → MainMenuScene → GameScene`.
3. Configure SDK keys and ad IDs via **Tools ▸ Sdks Settings** (the SDK Settings window).

> **Firebase** packages are vendored as local tarballs in `LocalPackages/*.tgz` and
> referenced by `file:` paths in `Packages/manifest.json`. Don't swap them for registry
> versions without coordinating — they're pinned to the analytics/remote-config stack.

## 🧱 Architecture

The app is built around **ScriptableObject-driven composition** — states, persisted
variables, and events are ScriptableObject assets wired into MonoBehaviours/prefabs via
`[SerializeField]`. Logic lives in SOs; scene objects are thin hosts.

- **App lifecycle** — `ApplicationBase` is the root `DontDestroyOnLoad` singleton; it
  wires lifecycle events and kicks off `AppStateMachine`.
- **State machine** — `AppStateMachine` (a ScriptableObject) runs a coroutine `Tick()`
  loop over `AppState` SOs (`Init → Execute → Tick → Exit`, plus `Resume`/`Pause`/`Cleanup`).
- **SDK init** — `SdksInit` orchestrates AppLovin MAX, Facebook, Adjust, and Firebase
  startup, separate from the gameplay state machine.
- **Persistence** — the `Mindstorm.Variables` package provides typed SO variables
  (`DBBool`, `DBInt`, …) backed by `DBManager` with Firebase-backed cloud save.
- **Events** — `Mindstorm.Events` provides `GameEvent` ScriptableObjects for decoupled pub/sub.

## 🧩 Features

Everything lives under `Assets/Features/<FeatureName>/` with a consistent internal layout
(`Scripts/`, `Prefabs/`, `Resources/`, `Objects/`, `Sprites/`). Major features:

`ApplicationFlow` · `AppStateMachine` · `Monetization` · `UMAds` · `Analytics` ·
`Store` / `UMStore` (IAP) · `Economy` · `Rewards` · `RemoteConfig` · `ServerTime` ·
`LiveOps` · `BattlePass` · `DailyReward` · `PiggyBank` · `StarterPack` · `Settings` ·
`Sound` · `Debugger`. Rendering uses URP.

Vendor/third-party code (AppLovin MaxSdk, Adjust, Facebook SDK, Feel/MoreMountains,
StompyRobot SRDebugger, Odin, ToonyColorsPro) lives under `Assets/ThirdParty/` and vendor
roots — treat it as read-only.

## 📓 Changelog

See [CHANGELOG.md](CHANGELOG.md) for the release history. The project follows
[Semantic Versioning](https://semver.org/); releases are tagged `v-x.y.z`.

Current release: **0.0.51**.
