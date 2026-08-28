# SDK Settings Window — Update Design

- **Date:** 2026-07-14
- **Branch:** `saqlain/external-device-id-changes`
- **Status:** Approved design, ready for implementation plan
- **Supersedes (partially):** `2026-06-19-sdk-settings-window-design.md` — this document
  amends the existing tool; the original architecture (three-piece split, Apply/Reload
  round-trip, editor-only) is unchanged and still authoritative for everything not
  re-specified here.

## Goal

Bring the SDK Settings window back in sync with the current `Mindstorm.SdksInitialization`
package, whose init components changed shape:

1. `FirebaseInit` is no longer a standalone prefab. It is now a **component on the same
   GameObject as `SdksInit`** inside `SdksInit.prefab` (wired via `[RequireComponent]`).
2. `SdksInit` and `AdjustInit` each gained new serialized fields, and they now **share two
   variables** (`CanShowEventLogs`, `UserAlreadyExist`). The developer should assign each
   shared variable **once** and have it applied to both components.

## Non-goals

- No runtime/package changes. This is editor-tool-only. In particular, the tool must **not**
  widen the visibility of `SdksInit`'s `[SerializeField] private` fields to public — it reads
  and writes them through `SerializedObject` instead. Keeping the change scoped to the tool
  is a deliberate decision.
- Does not change any SDK script schema or `MaxAdsConfig`.
- Does not edit the `FirebaseInit` component *reference* on `SdksInit` (auto-wired by
  `OnValidate`/`RequireComponent`) — it only surfaces whether that reference is assigned.

## What changed in the SDK components (drivers)

`SdksInit.prefab` GameObject now hosts three logical write-groups:

**`SdksInit` component**
- `bool EnableVerboseLogging`, `bool DisableAllLogs`, `float TimeOutSeconds` (public — unchanged)
- `[SerializeField] private Bool CanShowEventLogs` **(new, shared)**
- `[SerializeField] private DBBool UserAlreadyExist` **(new, shared)**
- `[SerializeField] private FirebaseInit FirebaseInit` **(new, read-only status only)**

**`FirebaseInit` component** (same GameObject; previously a separate prefab)
- `FirebaseRemoteData FirebaseRemoteData` (public)
- `Bool IsFirebaseInitialised` (public)

**`AdjustInit` component** (`AdjustInit.prefab`)
- `DBString CampaignName` **(new)**
- `DBBool UserAlreadyExist` **(new, shared)**
- `DBInt Level` **(new)**
- `DBString UserID` (unchanged)
- `Bool CanShowEventLogs` **(shared)**
- `string AdjustAndroidAppKey`, `string AdjustIosAppKey`,
  `AdjustEnvironment AdjustEnvironment`, `AdjustLogLevel AdjustLogLevel` (unchanged)

`CanShowEventLogs` and `UserAlreadyExist` are the **only** name+type matches across the two
components; the shared-variable scope is exactly these two.

## Data model changes (`SdkSettings`)

- **Remove:** `AdjustCanShowEventLogs` (folds into the shared field).
- **Add shared:** `Bool SharedCanShowEventLogs`, `DBBool SharedUserAlreadyExist` — single
  backing values used by both the SdksInit block and the Adjust section.
- **Add Adjust:** `DBString AdjustCampaignName`, `DBInt AdjustLevel`.
- **Keep:** `FirebaseRemoteData`, `IsFirebaseInitialised` (now sourced from `SdksInit.prefab`).
- **Add status flag:** `bool SdksInitFirebaseRefAssigned` (read-only; whether the
  `FirebaseInit` reference on the `SdksInit` component is wired).
- **`SdkTarget` enum:** remove `Firebase`. Firebase-missing detection folds into the SdksInit
  prefab check: the SdksInit target is missing if `SdksInit.prefab` is absent **or** the
  `FirebaseInit` component is absent from its root.

## Repository changes (`SdkSettingsRepository`)

- **Prefab paths:** keep `SdksInit.prefab` and `AdjustInit.prefab`. **Delete** the
  `FirebaseInit.prefab` path.
- **Single load/save per prefab.** Refactor `ApplyToPrefab` so it loads the prefab's **root
  GameObject once**, mutates every component it needs on that root (`SdksInit` public fields,
  `SdksInit` private shared fields, `FirebaseInit` fields), then saves once. `SdksInit.prefab`
  must not be opened/saved more than once per Apply.
- **Private serialized fields** (`SdksInit.CanShowEventLogs`, `SdksInit.UserAlreadyExist`):
  read/written via `SerializedObject` on the component, using `objectReferenceValue` (these
  are ScriptableObject references, not strings). The `FirebaseInit` reference is read-only:
  read `objectReferenceValue != null` into `SdksInitFirebaseRefAssigned`; never written.
- **Firebase fields:** obtained via `GetComponent<FirebaseInit>()` on the SdksInit prefab root;
  its public fields are read/written directly.
- **Shared-variable semantics (data-safe sync):** the two shared variables are dual-source
  (they exist on both components), and in the shipped template `SdksInit`'s copies are
  unassigned while `AdjustInit`'s are wired — so a naive "always force-write both" would let
  any Apply null out `AdjustInit`'s working references. To prevent that:
  - *Load:* prefer whichever component has a non-null value — read `SdksInit`'s value first
    (canonical), and fall back to `AdjustInit`'s when `SdksInit`'s is null. Add a divergence
    warning only when **both** components have the variable set and they differ.
  - *Apply:* write the single shared value to both components **only when it is non-null**. If
    the shared value is null, skip both writes and warn; never overwrite an already-wired
    reference with null. This mirrors the skip-if-missing pattern the other targets follow.

## UI changes (`SdkSettingsWindow`)

- **Shared fields render in both sections.** The two shared `ObjectField`s appear inside the
  **SdksInit block** (Max section) and again inside the **Adjust section**, both bound to
  `_settings.SharedCanShowEventLogs` / `_settings.SharedUserAlreadyExist`. Because they share a
  backing value, editing either instance updates the other; Apply writes both components.
- **Firebase section** stays, but its warning/source is the SdksInit prefab (not a separate
  prefab). Show a read-only indicator of whether the `FirebaseInit` reference on `SdksInit`
  is assigned (e.g. a disabled toggle or a HelpBox), driven by `SdksInitFirebaseRefAssigned`.
- **Adjust section** gains `ObjectField`s for `CampaignName` (`DBString`), `Level` (`DBInt`),
  and keeps `UserID` (`DBString`); its own standalone `CanShowEventLogs` field is removed in
  favor of the shared one.

## Testing / verification

Editor-only tool; verified by exercising it in the Unity Editor:
1. Open **Tools ▸ Sdks Settings** with the current prefabs → all sections populate, no
   spurious warnings; Firebase fields read from `SdksInit.prefab`; the FirebaseInit-assigned
   indicator reflects the prefab.
2. Assign the two shared variables once, Apply → both `SdksInit.prefab` and `AdjustInit.prefab`
   show the same references in their YAML; `SdksInit.prefab` was saved exactly once.
3. Edit new Adjust fields (`CampaignName`, `Level`), Apply, Reload → values persist.
4. Delete/rename a prefab → the corresponding section disables with a warning; Apply skips it
   without throwing.
