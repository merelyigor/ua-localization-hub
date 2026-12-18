# Where Winds Meet / Winds4UA — Stage 9 integration contract

Status: **STAGE 9 — REVIEWED / ACCEPTED**
Evidence checked: **2026-10-08**
Scope: read-only analysis; no game or production runtime changes.

Owner decisions recorded: stable game ID `where-winds-meet`; initial implementation scope is Steam-first; restore means return to the exact pre-Hub state, not guaranteed stock bytes. The original Stage 9 analysis preceded Stage 10 authorization; the current implementation handoff is recorded at the end of this document.

## Evidence boundary

- **Steam — LOCALLY VERIFIED:** Steam AppID `3564740`, manifest association, installed root markers, executable, and Steam locale directory were inspected read-only. The local Steam manifest reports build ID `25281753`.
- **Official launcher — no local installation verified:** public installer instructions and an independent localization-tools repository identify `LocalData/Patch/HD/oversea/locale/` as the client target and copy both locale files there. Folder names may guide bounded root discovery, but do not prove Official Launcher provenance. No real Official Launcher provenance or native E2E is claimed.
- Public facts below were checked against the [Winds4UA download instructions](https://winds4ua.com.ua/download), the [current public API documentation](https://winds4ua.com.ua/docs/public-api/releases), and read-only requests to the production API. The API host is `winds4ua.com.ua`.
- The current package was downloaded to isolated temporary storage, hash-checked and listed; entries were compared read-only with the local Steam locale directory. No archive content was copied to the game.

## Steam detection and root validation

Steam's library metadata associates AppID `3564740` with `installdir` `Where Winds Meet`; the installed root is the corresponding `steamapps/common/Where Winds Meet` directory. The manifest had `StateFlags=4` and `buildid=25281753` (also `TargetBuildID=25281753`).

Approved initial detection scope is Steam AppID `3564740`, stable game ID `where-winds-meet`, with root `<SteamLibrary>\\steamapps\\common\\Where Winds Meet`. Detection should use:

| Marker | Requirement | Meaning |
|---|---|---|
| Steam `libraryfolders.vdf` entry plus `appmanifest_3564740.acf` with matching AppID/install directory | Required for automatic Steam discovery | Associates the root with the expected Steam product; do not trust a path alone. |
| `Engine/Binaries/Win64r/wwm.exe` | Required root validation marker | Expected main executable exists under the manifest-derived root. |
| `Package/HD/oversea/locale/` | Required localization-target marker | Expected Steam locale target exists. |

The conjunction of Steam association and both product-specific paths is a bounded false-positive check; it is not proof of a particular game build or unmodified files. Manual selection must apply the same root checks. Do not infer the Steam library from a hard-coded drive.

The executable exists (60,421,624 bytes), but Windows version-resource fields inspected—FileVersion, ProductVersion, ProductName, FileDescription, CompanyName and OriginalFilename—are empty/zero. Other observed local version-like values are not yet authoritative compatibility inputs: `Engine/Binaries/Win64r/Built.version` reports `2026-09-02/r62419`; root `version.txt` reports the older `Beta v2.1.0`; locale `patch_version.json` contains `6408660` with undocumented semantics. Steam build ID is reliable as a Steam build identifier only; no API mapping to it was observed.

## Install targets and public instructions

Winds4UA's public manual instructions say to unpack the selected archive into the game directory and replace files, then launch the game and set its language to English. The Steam target is:

`Package/HD/oversea/locale/`

The public instructions document this Official-launcher target:

`LocalData/Patch/HD/oversea/locale/`

The page also instructs users to check that `translate_words_map_en` was replaced (for example by its size). It mentions `install_windows.bat` as installing the main and diff files using the public API and names LBK Launcher integration. The script was not run or used to mutate the game.

The current local Steam target contains 49 files. The two current package files are present, but their provenance is unknown:

| Relative path | Local size | Local SHA-256 | Evidence |
|---|---:|---|---|
| `Package/HD/oversea/locale/translate_words_map_en` | 51,720,778 | `573000ace8fad4a1cd5a2d1f81015ce14fee10b0f30aae0c94f34eb39bcd9a4c` | differs from the v2.6.2 package entry |
| `Package/HD/oversea/locale/translate_words_map_en_diff` | 11,838,700 | `f37ffe0fb7eba0fe2f3b77aecd7161529ec9d5ac8e801e3fca32e60d87ee27e2` | differs from the v2.6.2 package entry |

**ORIGINAL STOCK BASELINE NOT PROVEN.** These files could be game originals, prior localization output, or another build/mode. Owner has approved restore semantics as **pre-Hub state**, not guaranteed Steam stock bytes. Before the first Hub mutation of each target, record whether it existed, its exact previous bytes, size and SHA-256. Rollback/restore returns those exact bytes for pre-existing files and deletes files that did not exist before Hub management. User-facing UI must not say “Відновити оригінал” unless stock state can be proven; prefer **“Відновити попередній стан”**. This contract does not require proving current local bytes are stock.

## Current production API and mode contract

Canonical latest endpoint: `GET https://winds4ua.com.ua/api/public/v1/releases/latest`. Public documentation: [Winds4UA releases API](https://winds4ua.com.ua/docs/public-api/releases). The aggregate `GET https://winds4ua.com.ua/api/public/v1/releases` was also checked read-only and agrees with `/latest` for the current release and default package.

On 2026-10-08 both endpoints returned HTTP 200 JSON with `Cache-Control: public, max-age=300` and weak ETags. Aggregate ETag was `W/"376569417a65fbd65233ea1b4f8ccd26549a22c4192996670b325b9f3a1b42d2"`; latest ETag was `W/"5bf0d4458ba7cb8ea2e6ed9389c32ee5c5657d1b3cdd16bc4de2173b2960364f"`. A latest GET with the returned weak ETag in `If-None-Match` returned HTTP 200 with the same ETag; a valid 200 remains usable fresh metadata and this behavior is not a Hub blocker. `Last-Modified` was not observed.

Current release observed: version **`v2.6.2`** (string), published `2026-10-08T04:26:53+03:00`, `status=current`, `game_version=null`, `game_tested=true`, `translated_rows=179444`. The response contains `success`, `generated_at`, `data.current`, `data.history`, and `data.modes`. `data.history` had five entries: v2.6.2, v2.6.1, v2.6, v2.5, v2.4. History is informational; it is not an install source.

`data.modes[]` is dynamic presentation metadata; installability must be taken from `available` and the selected mode's current package metadata. Match a current file to its mode using `slug` plus `variant`; do not infer package identity from display label or top-level current URL. Unknown future modes and fields must not break parsing. `available=false` is not installable and currently carries empty URL plus null size/hash. Do not infer that unavailable modes are equivalent to another mode.

| Stable mode key / variant | Available | Current package metadata |
|---|---:|---|
| `ukrainian` / `default` | true | `https://winds4ua.com.ua/releases/v2.6.2/where_winds_meet-v2.6.2.zip`; 63,507,986 bytes; SHA-256 `9e808faaae64ca00b68903fd5969a2153208f13c1d6833057d5f7f7f0af11881` |
| `english-items` / `english_items` | false | URL empty; size/hash null; no current installable file |
| `english-terms` / `english_terms` | false | URL empty; size/hash null; no current installable file |

The download page now presents v2.6.2 consistently with the API. It documents the Steam locale path and an Official-launcher path, but only the Steam installation was locally verified. The page's general extraction wording should not be implemented as blind extraction into the locale folder: the package paths are game-root-relative under `Package/`.

The site helper `install_windows.bat` appears to reflect an older flow that can handle `_diff` as a separate archive, whereas the current v2.6.2 ZIP already contains both target files. This is recorded as external helper/documentation drift only. Hub must use the current API/package contract and must not execute or depend on the helper.

Historical note: a 2026-10-07 API snapshot observed v2.9 and three available mode artifacts, including identical extracted file bytes for the two English modes. The current authoritative API instead marks both English modes unavailable and supplies no current package for them. The old observation is not evidence of current installability, does not imply interchangeability, and is **not a Stage 10 blocker**.

## v2.6.2 archive manifest and comparison

The Ukrainian ZIP download matched the API-advertised byte count and SHA-256: actual size `63,507,986`; SHA-256 `9e808faaae64ca00b68903fd5969a2153208f13c1d6833057d5f7f7f0af11881`. It contains exactly two regular entries, no wrapper release directory, absolute paths, `..` traversal or symlink-like entries. The `Package/` root is directly relative to the Steam game root:

| Archive path | Size | Entry SHA-256 |
|---|---:|---|
| `Package/HD/oversea/locale/translate_words_map_en` | 51,708,288 | `89c0551cf4e55333cd23d524de81ca6bf8509e6af7f34adc29e750298c17ba77` |
| `Package/HD/oversea/locale/translate_words_map_en_diff` | 11,838,723 | `f6924b1983ba93e2c17e199dd202b97c92c192b7e76920a4bbdde8bab5a3f69a` |

Both target paths exist in the observed local Steam installation, and both differ from the v2.6.2 package hashes. The package would replace both files on this installation. The local bytes' stock/original provenance remains unproven; see the approved pre-Hub restore contract above. On other supported builds a target may be absent, so installation must support both replace and create semantics.

## Backup, rollback and restore-state requirements

The safe backup unit is a **manifest of individual target files plus their prior existence state**, not a blind directory copy. Before mutation record for each target: relative path, existed/missing, size, locally computed SHA-256, and recoverable bytes when it existed. A transaction journal must support partial application.

- Rollback after a failed install restores bytes of every pre-existing target and deletes every target that was absent before the transaction.
- Restore points must preserve the same existence metadata so mode changes and updates can be reversed safely.
- Installation state is committed only after all files are extracted, verified and applied; partial state is corruption/failure, not success.
- The API supplies no observed original files/source hash. Therefore restore must mean returning to exact **pre-Hub state**, not game stock. Do not label it “original”. Owner has approved this semantic contract; implementation must preserve per-file existence and bytes before the first Hub mutation.

Existing Hub `BackupStore`, install/restore services, state resolver, file fingerprint/monitor and rollback path are single-file BDO implementations centered on `languagedata_en.loc` and BDO `public_id`/patch semantics. They cannot represent a two-file install with absent-file rollback without a bounded multi-file transaction/state model. Stage 10 is **HIGH-RISK FILE MUTATION / PRE-COMMIT ARCHITECT REVIEW REQUIRED**.

## Installed identity and state recommendation

No BDO-style immutable `public_id` was observed. Do not use display label or version alone. Candidate exact artifact identity should include:

`(Owner-approved game id, mode slug, version string, selected archive SHA-256, selected archive size)`

Persist a verified per-target manifest containing each relative path, expected size and SHA-256, plus the transaction's pre-state existence/backup references. Resolve state as follows:

- exact selected mode + release identity and every target file matches expected hash/size → exact current mode installed;
- same version text but different mode slug or archive hash → not the exact target (mode change/update decision, not “installed”);
- current selected mode artifact hash differs from installed artifact → update candidate, after validating local files;
- missing or modified target file against installed manifest → corrupted/partially modified;
- no trustworthy installation manifest → unknown, never infer installed from file names alone.

This is a recommendation only; no storage schema is changed. Stable game ID `where-winds-meet` is **OWNER APPROVED** for future use; it is not registered in production by this Stage 9 analysis.

## Game version and compatibility limits

The current API reports `game_version=null` and `game_tested=true`. Steam supplies build ID `25281753`, but no semantic mapping or supported-build range connects it to localization release `v2.6.2`. EXE version resources are empty; `Built.version`, `version.txt`, and `patch_version.json` have no documented compatibility mapping. Thus:

1. Hub can identify/display a Steam build ID, but not a validated semantic game version from the inspected evidence.
2. The current API cannot assert compatibility with that local Steam build.
3. A hard compatibility gate cannot be safely implemented from these values.

Stage 10 must not claim compatibility or invent build ranges. Owner-approved interim behavior: the Hub may detect/display the local Steam build, label compatibility as **not confirmed by API**, and require explicit neutral user confirmation before install; per-file pre-Hub backup and rollback remain mandatory. If a future API provides authoritative build compatibility, integrate it only in a later bounded task. No external project was accessed or changed for this analysis.

## Existing Hub architecture fit

| Concern | Existing reusable component | BDO-specific assumption | WWM requirement | Stage 10 action |
|---|---|---|---|---|
| Game catalog | `GameCatalog`, `GameDefinition` pattern | production catalog explicitly creates BDO only | Steam-first WWM descriptor, Owner-approved ID `where-winds-meet` | register only under separately authorized Stage 10 |
| Detection | `GameDetector`, Steam library/appmanifest traversal | AppID 582660, BDO registry and `ads/languagedata_en.loc` | AppID 3564740 plus WWM EXE/locale markers | add WWM-specific markers; never reuse BDO paths |
| Session lifecycle | `SelectedGameSessionHost` lifecycle | concrete `BdoGameSession` composition | WWM-specific API/install/persistence composition | extend minimally after contracts, test A→B→A isolation |
| Persistence paths | `GamePersistencePaths` | current BDO data schemas | isolated path under confirmed stable game ID | reuse path scoping; separate incompatible state schema as needed |
| API/feed | `BdoUaApiClient` / BDO DTOs | numeric version, `public_id`, patch compatibility | string version, `files[]`, modes, no public ID | dedicated small WWM DTO/client; keep aggregate feed dynamic |
| Feed cache | `ReleaseFeedCache` | BDO current/public ID schema v1 | WWM feed identity/mode metadata | do not deserialize WWM into BDO schema; add scoped validated cache only if needed |
| Mode model/cards | `LocalizationMode`, mode card/policy | BDO `current` and `public_id` semantics | slug + variant + availability + archive metadata | map only proven fields; unknown modes remain dynamic |
| Release identity | BDO install metadata/state | public ID and numeric version | mode + string version + archive hash/size | persist immutable artifact identity and per-file installed manifest |
| Compatibility | BDO `compatible_with_official_patch` | numeric official patch comparison | no supported-build mapping | explicit unknown/unverified policy; no fabricated comparison |
| Download verification | `LocalizationInstaller` HTTPS/size/SHA | one direct file | ZIP archive plus extracted files | verify outer ZIP, safe entries, per-file manifest before mutation |
| Archive handling | existing update ZIP code is app self-update, not game installer | not applicable | path-safe locale-target extraction only | implement dedicated bounded WWM archive validation; never execute archive content |
| Install transaction | `LocalizationInstallService` | one `languagedata_en.loc` target | two-file coordinated transaction | high-risk journaled multi-file transaction with rollback |
| Backup | `BackupStore` | one file/original snapshot | file bytes + prior existence per target | extend/introduce WWM-specific manifest backup after schema review |
| Restore state | `RestoreOriginalService` | BDO official source and patch-matched snapshot | exact per-file pre-Hub state; not guaranteed stock | implement truthful “restore previous state” semantics; no “original” claim |
| Installed state | `LocalizationStateService` | one-file fingerprint + public ID | per-file manifest/hash and exact archive identity | add WWM resolver; unknown/corrupt states fail closed |
| File monitor | BDO fingerprint/monitor | one target file | monitor two target files and partial drift | scope monitor to WWM manifest and detect partial mutation |
| UI cards | existing target/mode cards | BDO mode policy | server mode labels, availability, test status | reuse presentation pattern, avoid claiming compatibility |
| Notifications | existing session-scoped notifications | BDO release identity | WWM version/mode/artifact identity | scope dedup keys by stable game ID + mode + archive identity |

## Stage 9 result and Stage 10 gate

At the time of Stage 9 analysis, Stage 9 — **REVIEWED / ACCEPTED** by external Architect: BLOCKER `0`, IMPORTANT `0`, OPTIONAL `0`. The accepted evidence covers Steam discovery, current production API and mode availability, the v2.6.2 archive, two-file mapping, pre-Hub restore, and compatibility limits. No runtime code changed in Stage 9.

At the time of the Stage 9 analysis, Stage 10 was **NOT STARTED** and required a separate bounded implementation task. The old identical-payload v2.9 issue is not a blocker: the current API marks both English modes unavailable and supplies no current artifacts for them. The Owner-approved stable ID remains `where-winds-meet`, scope is Steam-first, and Official launcher is deferred. The current API's `game_tested=true` does not assert compatibility with a particular Steam build; compatibility remains unconfirmed and requires neutral explicit user confirmation before mutation.

At the time of this Stage 9 analysis, Stage 10 had not started. Any WWM multi-file installation requires **HIGH-RISK FILE MUTATION / PRE-COMMIT ARCHITECT REVIEW REQUIRED**. Before the first Hub mutation, preserve each managed target's relative path, prior existence, bytes when present, size and SHA-256. Restore means exact pre-Hub state: restore existing files and remove Hub-created files that were absent before. Use **“Відновити попередній стан”**, not “Відновити оригінал”, unless an authoritative stock source contract is added later.

## Stage 10 implementation handoff — 2026-10-09

Stage 10 has now been implemented in the uncommitted working tree and locally validated; it is **PENDING EXTERNAL PRE-COMMIT ARCHITECT REVIEW**. This section records the implementation boundary, not external acceptance. The compile-time catalog now registers BDO and `where-winds-meet`; `IGameSession` is limited to common descriptor/lifetime operations, while WWM keeps dedicated `Winds4UaApiClient`, DTOs, Steam detector, package resolver/stager, poller, state store and installer.

Before every WWM write, MainForm requests the latest feed again and re-resolves the selected `slug + variant`; `current=null`, unavailable/invalid artifact, API failure, or package validation failure blocks download/mutation. Mode cards stay dynamic and every valid `data.modes[]` entry with `available=true` is shown. Its own HTTPS URL, size and SHA-256 are the package metadata; if `current.files[]` also has that exact mode, it must be unique and match those fields, while omission from `current.files[]` does not hide a valid mode. BDO feed/API/install/storage flows remain game-specific and unchanged in contract.

The package service validates HTTPS, declared outer size and SHA-256, limits archive structure/expanded size, rejects links/absolute/traversal/duplicate/unexpected entries, and stages exactly the two approved paths. The WWM transaction writes an operation journal and immediate prior bytes/state before mutation, applies/verifies both files, persists state only after verification, and rolls back both targets and state on failure/cancellation. Startup recovery verifies expected commit state before deciding cleanup versus rollback.

The versioned WWM state and pre-Hub snapshot are isolated under `games/where-winds-meet`. Restore is only to the exact pre-Hub state, with absent files deleted; it is blocked for changed managed bytes, invalid/missing snapshot, or changed/missing Steam build evidence. Official launcher support remains deferred. API does not map release compatibility to a Steam build, so neutral confirmation remains mandatory. No real game installation/restore was performed.

#### Owner UX correction — current Stage 10 presentation

Only API modes with `available=true` and valid per-mode package metadata are rendered. An exact-current installed mode shows `✓ Встановлено` without an Update action; a different current package for the same installed mode shows `Доступне оновлення` / `Оновити`; another installable mode shows `Доступно` / `Встановити`. The WWM action label is `Відновити оригінал`, while its safety contract remains the trusted first pre-Hub baseline of the management cycle—not independently verified Steam stock. Missing/invalid baseline, mismatched cycle/build, modified targets or unresolved recovery keep restore disabled.

This is **HIGH-RISK FILE MUTATION / PRE-COMMIT ARCHITECT REVIEW REQUIRED**. Owner native smoke remains pending; no commit, push, RC, tag or release was created.

## Stage 11A — Windows layout-aware detection and truthful presentation

Stage 11A separates installation provenance from filesystem layout. The common product marker is `Engine/Binaries/Win64r/wwm.exe`; detection accepts either `Package/HD/oversea/locale/` or `LocalData/Patch/HD/oversea/locale/`. Folder names such as `Where Winds Meet`, `wwm_standard` or `wwm_lite` are not required. Package and LocalDataPatch may coexist, and layout alone never establishes Steam, Epic Games or Official Launcher provenance.

At the Stage 11A boundary, automatic discovery was Steam-only and required the matching `appmanifest_3564740.acf` under a discovered Steam library, the matching AppID/install directory and the product markers. Stage 11B adds the Epic metadata provider described below. A manually selected ancestor is checked first as a root, then searched recursively within its tree on a background task with cancellation, deterministic bounded traversal and no reparse-point traversal. Inaccessible subtrees or exhausted safety bounds produce an incomplete result, never a confident single-root result. A saved/manual root without matching Steam or Epic metadata is `UnknownWindows`; there is no automatic Official Launcher attribution.

The UI labels only manifest-proven installations as Steam and shows the build as informational, explicitly unconfirmed compatibility. Other valid Windows roots are shown as `Знайдено Where Winds Meet`; missing roots are `Гру не знайдено`. At Stage 11A, detection of LocalDataPatch or unknown provenance did not enable mutation; the separately authorized Stage 11B below supersedes that mutation boundary. Android is outside this Windows-client scope.

Stage 11A is **REVIEWED / ACCEPTED**. Its detection-only mutation boundary was superseded by the separately authorized Stage 11B work below; no Stage 11A historical evidence is reinterpreted as mutation testing.

## Stage 11B — multi-layout Windows mutation (reviewed / accepted)

Stage 11B implementation is **REVIEWED / ACCEPTED** (implementation SHA `0ee0d819eb6f3f6fb404eb283095944d955f2a7f`; exact-SHA CI run `38470073111` succeeded with 1,180/1,180 tests). Android remains out of scope. The target layouts are `Package/HD/oversea/locale/` and `LocalData/Patch/HD/oversea/locale/`, each managing the same two logical Winds4UA files. The validated package remains Package-relative and is staged/verified before mapping those logical entries to the selected target; ZIP paths are never blindly extracted into the game.

Steam provenance requires the matching AppID `3564740` manifest and selects Package. Epic provenance requires a matching Epic Launcher `.item` manifest under `%ProgramData%/Epic/EpicGamesLauncher/Data/Manifests/`, WWM product identity and a validated install root; it selects Package. Official Launcher source is not automatically proven because no reliable launcher-native metadata source was available; manual roots remain `UnknownWindows`. UnknownWindows can mutate only when exactly one target layout exists. For an UnknownWindows root containing both layouts, target selection fails closed. No source is inferred from folder names or layout alone.

The persisted Stage 11B installation binding records normalized root, selected layout, exact managed relative paths and a deterministic fingerprint of non-managed executable metadata; provenance is established by the current detector evidence, not persisted as an authorization shortcut. This fingerprint is an installation-integrity/staleness binding, not a semantic game version or localization compatibility claim. Steam build-ID safeguards remain in force. Existing v1.2.10 Steam Package state/snapshot/journal remains readable as the legacy schema and is never reinterpreted as LocalDataPatch; newly written state uses the bound schema. Snapshot, rollback, journal recovery, exact prior existence/bytes/hash/size and relevant attributes continue to apply to both targets.

Automated mutation/recovery evidence is from isolated synthetic/temp roots for Steam Package, Epic Package, Official-like Standard/Lite LocalDataPatch, and UnknownWindows single/dual-layout cases. Real Steam files were read-only; real Epic/Official native E2E was not performed. External Architect implementation review accepted Stage 11B with BLOCKER `0`, IMPORTANT `0`, OPTIONAL `0`. The bounded compatibility UX follow-up below is separate from that accepted Stage 11B implementation and awaits its own exact-SHA CI and external review.

## Current compatibility UX handoff — no confirmation dialog

This Owner-authorized change supersedes both the earlier unconditional interim prompt and the later API-driven confirmation policy. Before each WWM install/update, the Hub still fetches `GET https://winds4ua.com.ua/api/public/v1/releases/latest` and uses that fresh response to resolve and validate the exact package; it does not use a previously displayed/cached feed for this decision.

- Once a valid, installable current package has been resolved, the Hub proceeds without showing a compatibility-confirmation dialog, regardless of `data.current.game_tested` being true, false, or missing.
- API failure, absent current release/package, unavailable mode, or invalid artifact still blocks download/mutation through the existing validation path.
- The Steam build ID remains informational and a snapshot-staleness safeguard. It does not itself cause a compatibility warning. `data.current.game_version` is not compared with Steam `buildid`; no authoritative mapping is defined.
- This behavior is the same for Steam, Epic Games, and UnknownWindows; it does not claim launcher-specific compatibility.

Historical Stage 9 observations and prior confirmation-policy decisions remain as recorded; this section describes the current implementation.

### Current Package v2 target (2026-12-15)

This correction supersedes the Package-only target lists in the earlier Stage 9 and Stage 11A/11B sections below. Detection accepts `Package/HD/oversea/v2/locale/` when that real directory is confirmed by `Package/HD/oversea/v2/MANIFEST` or both managed EN files. `Package/HD/oversea/locale/` and `LocalData/Patch/HD/oversea/locale/` remain supported. Steam and Epic prefer confirmed PackageV2 and fall back to Package; known official-client directory names with LocalData keep LocalData; unknown roots prefer PackageV2, then Package, and use the single LocalData layout only when no Package layout is available.

PackageV2 has its own root/layout/target binding in state, snapshot and journal. A trusted prior Package cycle whose two targets are absent may retire its metadata only after the exact root/layout/cycle is verified and no active journal remains; the new cycle starts with a fresh PackageV2 snapshot. Legacy schema-v1 state/snapshot metadata follows the same retirement path only when the unique manifest-proven Steam root, cycle linkage and backup integrity are proven. The validated ZIP remains Package-relative; entries are mapped to the selected target after staging.

### Legacy journal committed-outcome preservation

Before legacy schema migration, an active journal's complete original outcome is evaluated using the exact persisted-state SHA and all expected target manifests, after root/cycle ownership and integrity checks. An already committed install journal is rebound to the hash of the migrated state before state replacement, keeping subsequent recovery on the cleanup-only path. A committed restore retains its expected-absent state and does not manufacture a state; incomplete transactions keep rollback behavior. This correction changes Hub metadata only and does not mutate managed game targets.

### LocalData read-only override handling

Updated client-target decision: Steam and Epic metadata-proven installs write both localization files only to `Package/HD/oversea/locale/`; known official-client directory names (`wwm_standard`, `wwm_standart`, `wwm_lite`) with both layouts select LocalData, and an unproven root with only LocalData also selects LocalData. An unproven dual-layout root with a generic directory name keeps Package. The other layout is not mutated. These names guide target selection but do not establish launcher provenance. A trusted prior Hub cycle bound to another layout is transactionally restored before a new install cycle is created for the selected layout; invalid ownership, state, snapshots or journals still fail closed. LocalData target replacement preserves exact rollback bytes and attributes and removes `ReadOnly` only as required to replace the selected files.

## v1.2.11 RC #39 — legacy automatic Steam-root migration correction

Owner smoke of RC #39 / workflow run `38552297818` **FAILED**: an authentic v1.2.10-managed Steam installation could be automatically detected, while its valid schema-v1 state and pre-Hub snapshot had no persisted `Config.GamePath` because that release saved only manually selected paths. The current client therefore failed closed with RecoveryRequired. RC #39 is not accepted.

The corrective migration preserves the exact-root safety boundary. Existing saved-root evidence remains the preferred path. Without it, migration is allowed only for a unique automatically detected Steam AppID `3564740` Package root and a valid committed state/snapshot cycle whose exact two live target files match the legacy installed size/SHA manifests, whose snapshot backups pass integrity/cycle checks, and which has no conflicting schema-v2 binding. An active schema-v1 journal additionally requires transaction-known current target states and journal-specific snapshot-cycle proof: either it created that exact cycle (`CreatedPreHubSnapshot` and matching `OperationId`) or its valid previous-state payload references the snapshot cycle. Any present state must independently link to that same snapshot cycle. State linkage, an orphan operation directory, a Steam build ID, or transaction-known bytes alone do not establish journal ownership. Ambiguous detections, target mismatch, conflicting cycle/bindings, or orphan snapshots remain blocked and require explicit manual folder selection. Same build ID alone is never proof.

After all evidence validates, state, snapshot and any eligible journal metadata are each atomically rewritten to the root/layout/fingerprint-bound schema and the normalized root is saved in `Config.GamePath`; a process interruption between metadata writes is retryable only after the same binding/evidence checks. This migration changes Hub metadata/configuration only, never managed game targets. A manual exact-root selection remains the safe fallback when automatic ownership cannot be proven: only after the canonical selected root is successfully saved does the current session carry persisted-root evidence and immediately retry the same migration, without requiring restart. A failed save grants no evidence, and selecting a non-Steam root cannot bind legacy Steam metadata.

### v1.2.11 RC #40 — historical Steam build staleness correction

Owner smoke of RC #40 / workflow run `38825506167` **FAILED / NOT ACCEPTED / DO NOT REUSE**. The observed current Steam build was `25906190`, while the valid legacy pre-Hub snapshot recorded `25281753`; the client incorrectly treated historical build disagreement as binding invalidity and blocked the managed state.

Steam build ID is not installation/root identity evidence. Legacy schema-v1 state, snapshot and journal may retain different historical build IDs; those values are not rewritten to the current build and do not invalidate otherwise structurally sound metadata. Automatic migration still requires unique manifest-proven Steam root, Package layout, exact state/snapshot cycle, validated backup integrity, exact current managed target manifests (or journal-known target states), journal-specific cycle ownership, and no conflicting schema-v2 binding. Cross-root and ambiguous detection remain fail-closed.

Build staleness remains a separate safety policy: an incomplete journal with a different recorded Steam build cannot roll back into the newer installation, and Restore Original remains unavailable with a clear stale-snapshot message. A valid linked snapshot with stale build does not block recovery/migration or otherwise-safe install/update when live managed targets still match the trusted installed state. An orphan snapshot without trusted managed state remains fail-closed. This correction is under pre-commit review; RC #40 is not accepted.

### v1.2.11 RC #42 — external target change / reinstall correction (pre-commit)

Owner smoke of RC #42 / workflow run `38930894752` **FAILED / NOT ACCEPTED / DO NOT REUSE**. Read-only inspection found a trusted schema-v2 Steam Package state and linked, integrity-valid pre-Hub snapshot, without an active transaction journal. Both live managed targets differed from the previous installed manifest after the game had advanced from Steam build `25281753` to `25906190`. The client incorrectly returned `ModifiedFiles` during no-journal startup recovery, then suppressed fresh API installation along with Restore.

Current corrective contract: external target change by itself is a `NeedsReinstall` state only after binding, root/layout, linked snapshot structure and cycle integrity are validated and no unresolved journal exists. Startup completes without modifying game files. The card reports that game files changed and offers enabled `Встановити`; Restore remains independently unavailable when targets do not match managed state or the historical snapshot is stale. Fresh latest Winds4UA response and normal package validation remain mandatory.

For install/update from this state, exact current bytes/existence/attributes of both targets become the operation-specific rollback baseline, regardless of whether they match the previous Hub manifest or are independently known to be stock. The service verifies capture stability, journals it durably before mutation, rechecks the complete baseline immediately before the first replacement, and uses captured targets plus previous state as rollback truth. Failed/cancelled partial replacement restores that exact pre-operation state; failed rollback preserves recovery evidence. The historical pre-Hub snapshot is neither rewritten nor deleted; its stale build continues to disable Restore, but does not block reinstall. Corrupt/unbound state or snapshot, cross-root/layout evidence, unsafe targets and active unresolved journals remain blocked. This correction is in pre-commit review; RC #42 is not accepted and must not be reused.
