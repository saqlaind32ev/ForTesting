# SDK Initialization — UPM Package + Prefab Generator Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Extract the staged SDK-initialization code into an embedded UPM package `com.mindstorm.sdksinitialization` and add an editor generator that creates the `FirebaseInit` / `AdjustInit` / `SdksInit` prefabs into each consuming proto.

**Architecture:** Move the runtime scripts (plus their two Assembly-CSharp-bound leaf dependencies) into `Packages/com.mindstorm.sdksinitialization/Runtime` behind an `autoReferenced` asmdef, so app-side consumers keep compiling with zero edits (app→package references are allowed; package→Assembly-CSharp is not). An Editor asmdef hosts an idempotent prefab generator. This is a **move/repackage refactor with unchanged runtime behavior** — the verification target is "the existing LoadingScene flow still works," not new functionality.

**Tech Stack:** Unity 2022.3.62f2, C#, Unity Package Manager (embedded packages), asmdef assembly definitions, AppLovin MAX / Adjust / Facebook / Firebase SDKs, `com.mindstorm.*` package ecosystem.

## Global Constraints

- **No CLI build/test loop.** This is a Unity project (CLAUDE.md). Per the Superpowers instruction-priority rule, CLAUDE.md overrides the skill's automated-TDD default. Every task's "test" is a manual Unity check: focus the Editor, let it recompile, and confirm **0 errors in the Console** (plus the task-specific Package Manager / Resources / Play-mode checks). There is no `pytest`-shaped red-green cycle here.
- **Preserve script GUIDs.** Always move `.cs` **and** its `.cs.meta` together (use `git mv`). Moving a `.cs` without its `.meta` mints a new GUID and breaks every serialized reference.
- **Package assembly must never reference `Assembly-CSharp`.** This is the feasibility premise. Order tasks so leaf dependencies land in the package *before* the scripts that depend on them — every intermediate state must compile.
- **Preserve namespaces exactly:** `Mindstorm.SdksInitialization` (the 3 scripts), `Analytics` (AdjustAdID), `AudienceNetwork` (AdSettings). Consumers resolve these by namespace.
- **Embedded packages under `Packages/` auto-register** — no `Packages/manifest.json` edit is needed. (Verified: no embedded packages exist yet.)
- **Folder vs namespace spelling mismatch is intentional:** generated assets go in `Assets/SdkInitialization/Resources/`; namespace stays `SdksInitialization`. Do not normalize.

### Verified facts (use these exact values)

| Thing | Value |
|---|---|
| Staged scripts location | `Assets/Features/Monetization/Scripts/SdkInitializationPackage/` |
| `SdksInit.cs` GUID | `02e150786195e4431ad30483405d5848` |
| `AdjustInit.cs` GUID | `60e4a765634c04e58b5ef960ad15ae65` |
| `FirebaseInit.cs` GUID | `8759154c8b11c4edeb3d0c85cdb139ce` |
| `AdjustAdID.cs` (leaf) | `Assets/Features/Analytics/Scripts/AdjustAdID.cs`, GUID `e5c2a185560624a55b09e22422b7f139`, namespace `Analytics` |
| `AdSettings.cs` (leaf) | `Assets/Features/Monetization/Scripts/AdSettings.cs`, GUID `fca7638013f2428bba7b9f3d735bce51`, namespace `AudienceNetwork` |
| Old combined prefab | `Assets/Features/Monetization/Prefabs/SdksInit.prefab`, GUID `f6c17599209974664b9481a47b037e12`, referenced **12×** in `Assets/Scenes/LoadingScene.unity` |
| App-side consumer (stays in Assembly-CSharp) | `Assets/Features/Monetization/Scripts/AdsInitOnPostMaxInit.cs`, `Assets/Features/Settings/Scripts/SettingsAdjustID.cs` |

### Runtime asmdef references (exact asmdef NAMES — confirmed)

`MaxSdk.Scripts`, `AdjustSdk.Scripts`, `Facebook`, **`MSAnalytics.Runtime`** (⚠️ the spec's table said `Mindstorm.Analytics` — that is the C# *namespace*; the asmdef *name* is `MSAnalytics.Runtime`), `Mindstorm.Variables`, `Mindstorm.RemoteConfig`. Firebase is precompiled DLLs, auto-referenced when `overrideReferences: false`.

---

### Task 1: Package skeleton (package.json + asmdefs)

Creates an empty, compilable embedded package and confirms Package Manager picks it up. No scripts yet.

**Files:**
- Create: `Packages/com.mindstorm.sdksinitialization/package.json`
- Create: `Packages/com.mindstorm.sdksinitialization/Runtime/Mindstorm.SdksInitialization.asmdef`
- Create: `Packages/com.mindstorm.sdksinitialization/Editor/Mindstorm.SdksInitialization.Editor.asmdef`

**Interfaces:**
- Produces: Runtime asmdef named `Mindstorm.SdksInitialization` (`autoReferenced: true`); Editor asmdef named `Mindstorm.SdksInitialization.Editor` that references the Runtime asmdef. Later tasks drop `.cs` files into `Runtime/` and `Editor/` with no further asmdef edits.

- [ ] **Step 1: Create `package.json`**

```json
{
  "name": "com.mindstorm.sdksinitialization",
  "displayName": "Mindstorm SDK Initialization",
  "version": "0.0.1",
  "description": "Orchestrates MAX + Facebook init and Firebase/Adjust SDK initialization for Mindstorm prototypes.",
  "unity": "2022.3",
  "author": {
    "name": "Mindstorm Studio",
    "url": "https://mindstormstudios.com"
  },
  "category": "SDK",
  "publishConfig": {
    "registry": "https://packages.mindstormstudios.com"
  },
  "dependencies": {
    "com.mindstorm.analytics": "0.1.15",
    "com.mindstorm.variables": "0.0.1",
    "com.mindstorm.remoteconfig": "0.0.1"
  }
}
```

> Firebase / MAX / Adjust / Facebook are intentionally **not** dependencies — they are assumed present in the consuming proto (documented, not pinned, to avoid version conflicts).

- [ ] **Step 2: Create the Runtime asmdef**

`Packages/com.mindstorm.sdksinitialization/Runtime/Mindstorm.SdksInitialization.asmdef`:

```json
{
  "name": "Mindstorm.SdksInitialization",
  "rootNamespace": "",
  "references": [
    "MaxSdk.Scripts",
    "AdjustSdk.Scripts",
    "Facebook",
    "MSAnalytics.Runtime",
    "Mindstorm.Variables",
    "Mindstorm.RemoteConfig"
  ],
  "includePlatforms": [],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false
}
```

> `autoReferenced: true` is what keeps `SettingsAdjustID` and `AdsInitOnPostMaxInit` (in Assembly-CSharp) compiling unchanged. `overrideReferences: false` lets Firebase precompiled DLLs auto-reference.

- [ ] **Step 3: Create the Editor asmdef**

`Packages/com.mindstorm.sdksinitialization/Editor/Mindstorm.SdksInitialization.Editor.asmdef`:

```json
{
  "name": "Mindstorm.SdksInitialization.Editor",
  "rootNamespace": "",
  "references": [
    "Mindstorm.SdksInitialization"
  ],
  "includePlatforms": ["Editor"],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false
}
```

- [ ] **Step 4: Verify in Unity**

Focus the Unity Editor and let it import/recompile. Confirm:
- Console shows **0 errors**.
- **Window → Package Manager → In Project** lists **"Mindstorm SDK Initialization" 0.0.1**.
- `Packages/packages-lock.json` gains a `com.mindstorm.sdksinitialization` entry (`"source": "embedded"`).

Expected: all three pass. If the package does not appear, check `package.json` JSON validity and that it sits directly under `Packages/com.mindstorm.sdksinitialization/`.

- [ ] **Step 5: Commit**

```bash
git add Packages/com.mindstorm.sdksinitialization Packages/packages-lock.json
git commit -m "feat: scaffold com.mindstorm.sdksinitialization embedded package"
```

---

### Task 2: Move leaf dependencies into the package

Moves the two Assembly-CSharp-bound leaves (`AdjustAdID`, `AdSettings`) into the package Runtime **first**, so when the three orchestrator scripts arrive in Task 3 their dependencies already live in the same assembly. App-side consumers (`SettingsAdjustID`, `AdsInitOnPostMaxInit`) keep resolving them via `autoReferenced`.

**Files:**
- Move: `Assets/Features/Analytics/Scripts/AdjustAdID.cs` (+ `.meta`) → `Packages/com.mindstorm.sdksinitialization/Runtime/AdjustAdID.cs`
- Move: `Assets/Features/Monetization/Scripts/AdSettings.cs` (+ `.meta`) → `Packages/com.mindstorm.sdksinitialization/Runtime/AdSettings.cs`

**Interfaces:**
- Consumes: Runtime asmdef from Task 1 (references `AdjustSdk.Scripts`, `Mindstorm.Variables` — the only deps of `AdjustAdID`; `AdSettings` is a self-contained iOS DllImport shim with no external deps).
- Produces: `Analytics.AdjustAdId` and `AudienceNetwork.AdSettings` now live in `Mindstorm.SdksInitialization`, auto-referenced by Assembly-CSharp.

- [ ] **Step 1: Move both files with their meta (preserves GUIDs)**

```bash
cd /Users/saqlainnawaz/REPOS/ProtoStarterTemplate
git mv Assets/Features/Analytics/Scripts/AdjustAdID.cs      Packages/com.mindstorm.sdksinitialization/Runtime/AdjustAdID.cs
git mv Assets/Features/Analytics/Scripts/AdjustAdID.cs.meta Packages/com.mindstorm.sdksinitialization/Runtime/AdjustAdID.cs.meta
git mv Assets/Features/Monetization/Scripts/AdSettings.cs      Packages/com.mindstorm.sdksinitialization/Runtime/AdSettings.cs
git mv Assets/Features/Monetization/Scripts/AdSettings.cs.meta Packages/com.mindstorm.sdksinitialization/Runtime/AdSettings.cs.meta
```

- [ ] **Step 2: Confirm GUIDs are intact after the move**

```bash
grep guid Packages/com.mindstorm.sdksinitialization/Runtime/AdjustAdID.cs.meta
grep guid Packages/com.mindstorm.sdksinitialization/Runtime/AdSettings.cs.meta
```

Expected: `e5c2a185560624a55b09e22422b7f139` and `fca7638013f2428bba7b9f3d735bce51` — unchanged from the values in Global Constraints.

- [ ] **Step 3: Verify in Unity**

Focus the Editor, let it recompile. Confirm:
- Console shows **0 errors** — in particular `Assets/Features/Settings/Scripts/SettingsAdjustID.cs` still resolves `Analytics.AdjustAdId` (this is the spec's open-item #3 pass condition), and nothing references the old `Assets/Features/.../AdSettings.cs` path.

Expected: PASS. If `SettingsAdjustID` reports `AdjustAdId` not found, confirm the Runtime asmdef has `autoReferenced: true` and that `AdjustAdID.cs` kept namespace `Analytics`.

- [ ] **Step 4: Commit**

```bash
git add -A
git commit -m "refactor: move AdjustAdID + AdSettings into sdksinitialization package"
```

---

### Task 3: Move the three orchestrator scripts into the package

With their leaf deps already in the package, the three staged scripts can now move in and compile.

**Files:**
- Move: `Assets/Features/Monetization/Scripts/SdkInitializationPackage/SdksInit.cs` (+ `.meta`) → `Packages/com.mindstorm.sdksinitialization/Runtime/SdksInit.cs`
- Move: `Assets/Features/Monetization/Scripts/SdkInitializationPackage/AdjustInit.cs` (+ `.meta`) → `Packages/com.mindstorm.sdksinitialization/Runtime/AdjustInit.cs`
- Move: `Assets/Features/Monetization/Scripts/SdkInitializationPackage/FirebaseInit.cs` (+ `.meta`) → `Packages/com.mindstorm.sdksinitialization/Runtime/FirebaseInit.cs`
- Delete: `Assets/Features/Monetization/Scripts/SdkInitializationPackage/` (emptied folder + its `.meta`)

**Interfaces:**
- Consumes: Runtime asmdef (Task 1) refs `MaxSdk.Scripts`, `AdjustSdk.Scripts`, `Facebook`, `MSAnalytics.Runtime`, `Mindstorm.Variables`, `Mindstorm.RemoteConfig` + Firebase DLLs; leaf types `Analytics.AdjustAdId`, `AudienceNetwork.AdSettings` (Task 2).
- Produces: `Mindstorm.SdksInitialization.SdksInit` (MonoBehaviour, scene-placed; static `OnPostMaxInit` event + `LoadingProgressStartedEvent`/`TimeOutEvent`/`LoadingProgressFinishedEvent` UnityEvents; static `[RuntimeInitializeOnLoadMethod] InitSDK()` that `Resources.Load`s `FirebaseInit`/`AdjustInit`), `FirebaseInit` (component, `Initialise()`), `AdjustInit` (component, `InitAdjust()`). `AdsInitOnPostMaxInit` (Assembly-CSharp) subscribes to `OnPostMaxInit` — unchanged.

- [ ] **Step 1: Move the three scripts with their meta**

```bash
cd /Users/saqlainnawaz/REPOS/ProtoStarterTemplate
S=Assets/Features/Monetization/Scripts/SdkInitializationPackage
D=Packages/com.mindstorm.sdksinitialization/Runtime
git mv $S/SdksInit.cs      $D/SdksInit.cs
git mv $S/SdksInit.cs.meta $D/SdksInit.cs.meta
git mv $S/AdjustInit.cs      $D/AdjustInit.cs
git mv $S/AdjustInit.cs.meta $D/AdjustInit.cs.meta
git mv $S/FirebaseInit.cs      $D/FirebaseInit.cs
git mv $S/FirebaseInit.cs.meta $D/FirebaseInit.cs.meta
```

- [ ] **Step 2: Delete the emptied staging folder + its meta**

```bash
git rm -r Assets/Features/Monetization/Scripts/SdkInitializationPackage
git rm Assets/Features/Monetization/Scripts/SdkInitializationPackage.meta 2>/dev/null || true
```

- [ ] **Step 3: Confirm GUIDs intact**

```bash
grep guid Packages/com.mindstorm.sdksinitialization/Runtime/SdksInit.cs.meta
grep guid Packages/com.mindstorm.sdksinitialization/Runtime/AdjustInit.cs.meta
grep guid Packages/com.mindstorm.sdksinitialization/Runtime/FirebaseInit.cs.meta
```

Expected: `02e150786195e4431ad30483405d5848`, `60e4a765634c04e58b5ef960ad15ae65`, `8759154c8b11c4edeb3d0c85cdb139ce` — unchanged.

- [ ] **Step 4: Verify in Unity (incl. Firebase DLL checkpoint — spec open-item #2)**

Focus the Editor, let it recompile. Confirm **0 errors in the Console**.

Firebase checkpoint: if `FirebaseInit.cs` reports `Firebase.Analytics` (`FirebaseAnalytics`) cannot be resolved, the precompiled DLLs were not auto-referenced. Remediation: in the Runtime asmdef set `"overrideReferences": true` and add the Firebase DLLs (e.g. `Firebase.Analytics.dll`, `Firebase.App.dll`) to `precompiledReferences`, OR confirm the Firebase DLL `.meta` files have "Auto Reference" enabled. Re-verify 0 errors before continuing.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "refactor: move SdksInit/AdjustInit/FirebaseInit into package, drop staging folder"
```

---

### Task 4: Editor prefab generator

Adds the idempotent generator that creates the three bare prefabs into `Assets/SdkInitialization/Resources/` (bare = no SO references wired; the developer wires them per proto).

**Files:**
- Create: `Packages/com.mindstorm.sdksinitialization/Editor/SdkInitializationPrefabGenerator.cs`

**Interfaces:**
- Consumes: runtime types `Mindstorm.SdksInitialization.SdksInit` / `FirebaseInit` / `AdjustInit` (Task 3), via the Editor asmdef's reference to the Runtime asmdef.
- Produces: prefabs `Assets/SdkInitialization/Resources/{FirebaseInit,AdjustInit,SdksInit}.prefab`; menu item `Mindstorm/SDK Initialization/Generate Prefabs`.

- [ ] **Step 1: Write the generator**

```csharp
using UnityEditor;
using UnityEngine;
using Mindstorm.SdksInitialization;

namespace Mindstorm.SdksInitialization.EditorTools
{
    /// <summary>
    /// Generates the bare SDK-init prefabs into Assets/SdkInitialization/Resources/.
    /// Idempotent: never clobbers an existing prefab (so developer wiring survives).
    /// Auto-runs once per editor session and is also exposed as a menu item.
    /// </summary>
    public static class SdkInitializationPrefabGenerator
    {
        private const string ResourcesFolder = "Assets/SdkInitialization/Resources";
        private const string SessionKey = "Mindstorm.SdksInitialization.PrefabsChecked";

        [InitializeOnLoadMethod]
        private static void AutoRun()
        {
            // Run at most once per editor session; never touch AssetDatabase mid domain-reload.
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += () => Generate(false);
        }

        [MenuItem("Mindstorm/SDK Initialization/Generate Prefabs")]
        private static void GenerateMenu() => Generate(true);

        private static void Generate(bool logWhenNothingToDo)
        {
            EnsureResourcesFolder();

            bool created = false;
            created |= CreatePrefabIfMissing<FirebaseInit>("FirebaseInit");
            created |= CreatePrefabIfMissing<AdjustInit>("AdjustInit");
            created |= CreatePrefabIfMissing<SdksInit>("SdksInit");

            if (created)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            else if (logWhenNothingToDo)
            {
                Debug.Log("[SdkInitialization] All prefabs already present — nothing generated.");
            }
        }

        private static void EnsureResourcesFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/SdkInitialization"))
                AssetDatabase.CreateFolder("Assets", "SdkInitialization");
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder("Assets/SdkInitialization", "Resources");
        }

        private static bool CreatePrefabIfMissing<T>(string name) where T : Component
        {
            string path = $"{ResourcesFolder}/{name}.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return false; // never clobber developer wiring

            var go = new GameObject(name);
            try
            {
                go.AddComponent<T>();
                PrefabUtility.SaveAsPrefabAsset(go, path);
                Debug.Log($"[SdkInitialization] Generated {path}");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
            return true;
        }
    }
}
```

- [ ] **Step 2: Verify auto-generation in Unity**

Focus the Editor, let it recompile. On the deferred `delayCall`, confirm:
- Console shows **0 errors** and three `[SdkInitialization] Generated ...` logs.
- `Assets/SdkInitialization/Resources/` contains `FirebaseInit.prefab`, `AdjustInit.prefab`, `SdksInit.prefab`, each with its corresponding component attached.

Expected: PASS.

- [ ] **Step 3: Verify idempotency via the menu item**

Run **Mindstorm → SDK Initialization → Generate Prefabs**. Confirm:
- No prefab is overwritten (no new "Generated" logs); Console shows the "already present — nothing generated" log instead.

Expected: PASS — existing prefabs are left untouched.

- [ ] **Step 4: Commit**

```bash
git add Packages/com.mindstorm.sdksinitialization/Editor Assets/SdkInitialization
git commit -m "feat: editor generator for SDK-init prefabs (idempotent, auto + menu)"
```

---

### Task 5: Migration — retire the old prefab and rewire LoadingScene

Replaces the stale combined `SdksInit.prefab` (still wired to the old script with `InterstitialSystem`/`InterstitialAd` serialized fields the new `SdksInit` no longer has, plus a `FirebaseInit` child) with the freshly generated prefab. **This is a manual Editor step** — the generated prefab has a new GUID and the old prefab has stale fields, so swapping GUIDs in the `.unity` text is wrong.

**Files:**
- Modify: `Assets/Scenes/LoadingScene.unity` (manual, in the Editor)
- Delete: `Assets/Features/Monetization/Prefabs/SdksInit.prefab` (+ `.meta`)

**Interfaces:**
- Consumes: generated `Assets/SdkInitialization/Resources/SdksInit.prefab` (Task 4).
- Produces: `LoadingScene` hosting the new `SdksInit` instance with its SO references wired; the old prefab asset (GUID `f6c17599209974664b9481a47b037e12`) removed.

- [ ] **Step 1: Rewire the scene in the Unity Editor**

1. Open `Assets/Scenes/LoadingScene.unity`.
2. Select the existing old `SdksInit` GameObject in the hierarchy and **delete** it.
3. Drag `Assets/SdkInitialization/Resources/SdksInit.prefab` into the scene.
4. In the Inspector, wire the new `SdksInit`'s serialized SO references (loading-progress UnityEvent targets, MAX/config SOs as the proto requires).
5. **Save the scene** (Ctrl/Cmd+S).

- [ ] **Step 2: Delete the old prefab asset**

```bash
cd /Users/saqlainnawaz/REPOS/ProtoStarterTemplate
git rm Assets/Features/Monetization/Prefabs/SdksInit.prefab Assets/Features/Monetization/Prefabs/SdksInit.prefab.meta
```

- [ ] **Step 3: Confirm no dangling references to the old prefab**

```bash
grep -c f6c17599209974664b9481a47b037e12 Assets/Scenes/LoadingScene.unity || echo "0 references (good)"
```

Expected: `0 references (good)`. Any remaining match means the old instance was not fully removed in Step 1 — return to the Editor and remove it.

- [ ] **Step 4: Verify in Unity**

Focus the Editor, let it import. Confirm Console shows **0 errors** and `LoadingScene` opens with the new `SdksInit` instance and no missing-script / missing-reference warnings.

- [ ] **Step 5: Commit**

```bash
git add -A
git commit -m "refactor: replace old SdksInit prefab with generated one in LoadingScene"
```

---

### Task 6: End-to-end smoke test (the spec's "runtime flow unchanged" invariant)

The whole point of the refactor is that behavior is unchanged. Nothing in Tasks 1–5 actually exercises the runtime flow — this task does. No code changes; if it fails, debug via `superpowers:systematic-debugging`.

**Files:** none (verification only).

- [ ] **Step 1: Play the LoadingScene**

In the Unity Editor, open `Assets/Scenes/LoadingScene.unity` and press **Play** (LoadingScene is the Build Settings entry point).

- [ ] **Step 2: Confirm the init chain (watch the Console)**

Verify, in order:
- MAX initializes → `SdksInit.PostMaxInit()` fires the static `OnPostMaxInit` event.
- Facebook init runs (`FB.Init` / `ActivateApp`).
- The `[RuntimeInitializeOnLoadMethod] InitSDK()` `Resources.Load`s `FirebaseInit` and `AdjustInit` from `Assets/SdkInitialization/Resources/`, instantiates both, and runs `Initialise()` / `InitAdjust()` — no "Resources.Load returned null" errors.
- `AdsInitOnPostMaxInit` (Assembly-CSharp) receives `OnPostMaxInit`, registers ad callbacks, and calls `LoadAds()`.
- `LoadingProgressStartedEvent` / `LoadingProgressFinishedEvent` (and `TimeOutEvent` on the fallback path) fire as expected.
- The app proceeds to `MainMenuScene` / `GameScene` per `MainMenuConfig.IsMainMenuUnlocked`.

Expected: full chain completes with **0 errors**.

- [ ] **Step 3: Update the graph and finish**

```bash
cd /Users/saqlainnawaz/REPOS/ProtoStarterTemplate
graphify update .
```

Then proceed to `superpowers:finishing-a-development-branch` for merge/PR.

---

## Notes carried from the spec (do not re-litigate)

**Out of scope:** wiring `AdsInitOnPostMaxInit` into a scene (it stays a new, unplaced app-side component); auto-wiring SO references on generated prefabs (developer wires manually, by decision); publishing to `packages.mindstormstudios.com` (embedded-only for now); replacing the commented-out `Loading.SdkProgress` calls with the new UnityEvent-driven loading bar (tracked separately).
