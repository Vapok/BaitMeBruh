# 1.0.8 - Deep-Sea Net Capacity & Trap Settings
* **Trap Configuration (`Configuration/ConfigRegistry.cs`)**:
  * Added five server-synced (`IsAdminOnly = true`) settings under `Trap Settings` with `AcceptableValueRange` bounds: `CreelMaxCapacity` (default `3`), `CoastalNetMaxCapacity` (default `2`), `CoastalNetMinutesPerFish` (default `10.0`), `DeepNetMaxCapacity` (default `20`), and `DeepNetMinutesPerFish` (default `12.0`).
* **Deep-Sea Net Defaults (`Content/TrapPieceManager.cs`)**:
  * Updated `RegisterDeepNet` prefab defaults to `m_maxCapacity = 20` and `m_secPerUnit = 720f` (12 minutes per fish).
* **Passive Trap Behavior (`Components/PassiveTrap.cs`)**:
  * Added `GetMaxCapacity()` and replaced all four direct `m_maxCapacity` reads (`GetHoverText`, `GetStatusHoverText`, `UpdateTrap`) so existing placed traps adopt config changes without rebuilding.
  * Extended `GetSecPerUnit()` to resolve configured intervals for `BaitCreel`, `CoastalNet`, and `DeepNet`.
  * Updated `GetMaxFuel()` to scale cleanly to at least `GetMaxCapacity()` rounded up to a multiple of `GetUnitsPerFuel()`, and guarded `GetUnitsPerFuel()` with `Mathf.Max(1, ...)`.
  * Clamped `GetTimeSinceLastUpdate()` elapsed seconds to `MaxOfflineSeconds` (`86400f`) instead of returning `0f` when `delta.TotalDays > 1.0`.
  * Updated `GetHarvestItemDisplayName()` to scan all entries in `s_trapItems` and fall back to `$item_fish_raw` / `$item_fishingbait` when multiple distinct prefab types are present.
* **Localization & Documentation (`Translations/*.json`, `README.md`)**:
  * Updated `tutorial_gc_deepnet_text` across all 34 translation JSON files to remove the hardcoded two-fish capacity phrasing.
  * Updated `README.md` trap specifications table and server configuration reference.

# 1.0.7 - Store Packaging & Dependency Alignment
* **Dual-Flavor Store Build Pipeline**:
  * Updated internalized dependency `Vapok.Valheim.Common` to `3.1032.2`.
  * Added MSBuild `StoreTarget=Hexium` configuration so Thunderstore `Release` builds link the clean public NuGet package while Hexium, Nexus Mods, and GitHub Releases link the guarded `Hexium` build.

# 1.0.6 - Valheim 1.0.32 Update & Dependency Alignment
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1032.1.
  * Updated `JotunnLib` to 2.30.3 and aligned game assembly references to Valheim 1.0.32.

# 1.0.5 - Glowfin Eitr Mead Recipe Fix & Valheim 1.0.30 Update
* **Glowfin Eitr Mead Base Recipe Prefab Fix (`Content/Factories/FoodFactory.cs`)**:
  * Corrected default ingredient prefab in `Recipe_GlowfinEitrMeadBase` from `Magecap:2` to canonical `MushroomMagecap:2`, resolving Jotunn `MockResolveFailure: Mock 'Magecap' ItemDrop could not be resolved`.
* **TMP Default Font Fallback (`UI/FishingTensionHud.cs`)**:
  * Assigned `TMP_Settings.defaultFontAsset` prior to adding `TextMeshProUGUI` components on `BaitText`, `CenterText`, and `StrikePrompt`, eliminating Unity `The LiberationSans SDF Font Asset was not found` log warnings during HUD initialization.
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1030.1.
  * Aligned game assembly references to Valheim 1.0.30.

# 1.0.4 - Valheim 1.0.21 Update & Dependency Alignment
* **Dependency & Engine Alignment**:
  * Inherited `VapokModBase` to declare `[BepInIncompatibility("IAmOnTheInternetAndItIsScary.NoPopUpsInMyValheim")]`.
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1021.2.
  * Aligned game assembly references to Valheim 1.0.21 and BepInEx 5.4.2360.

# 1.0.3 - Item Stand Display & Dependency Updates
* **Item Stand Display**:
  * Corrected orientation settings and attachment parent offsets on horizontal item stands in `FoodFactory`.
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1020.1.
  * Aligned game assembly references to Valheim 1.0.20.

# 1.0.2 - Dependency Updates & Stability
* **Dependency & Engine Alignment**:
  * Updated internalized dependency `Vapok.Valheim.Common` to 3.1017.1.
  * Aligned game assembly references to Valheim 1.0.17.

# 1.0.1 - Recipe & Documentation Adjustments

### Crafting & Station UI Alignment
* **Deep-Sea Anchored Net Kit (`ItemFishnetDeep`)**:
  * Reduced default crafting cost in `NetKitManager.cs` from 5 ingredients to 4 (`ElderBark:15,IronNails:12,Chain:4,Guck:4`), eliminating raw `Iron:6` to prevent exceeding Valheim's 4-ingredient station UI display limit (`m_recipeRequirementList`).
  * Updated recipe references across `README.md` and `Docs/baitmebruh_technical_spec.md`.

### Documentation & Asset Alignment
* **README Recipe Synchronization**:
  * Corrected `Swamp Fish Broth` (`BlackSoup`) recipe in `README.md` to `1x Giant Herring, 2x Honey, 2x Turnip` yielding `2x BlackSoup` (replacing legacy bloodbag/entrails placeholder).
  * Corrected `Heavy Fishing Bait` (`FishingBaitOcean`) recipe in `README.md` to `20x Fishing Bait, 2x Serpent Scale, 4x Guck` (replacing legacy chitin/serpent meat placeholder).
* **Primitive Fishing Rod Asset Icon**:
  * Exported `I_FishingRodPrimitive.png` into `images/` directory and updated `README.md` to display the custom rod sprite instead of the vanilla `fishingrod.png` icon.

# 1.0.0 - Initial Release

### Core Architecture & Framework
* **Target Runtimes & Dependencies**:
  * Compiled for BepInEx 5.4.2350, Jotunn 2.30.2, and Valheim 1.0.17 publicized assemblies under Unity 6 (`6000.0.75f1`) .NET Framework 4.8.
  * Internalized `Vapok.Valheim.Common.dll` (v3.1016.24) via MSBuild `ILRepack` into `BaitMeBruh.dll`.
  * Synchronized server-enforced configurations using `ConfigSyncBase` with local client UI overrides.
  * Isolated all client UI and engine rendering hooks with `GUIManager.IsHeadless()` for dedicated server safety.

### Early Rod Progression & 3D Assets
* **Primitive Fishing Rod (`FishingRodPrimitive`)**:
  * Implemented `RodManager.cs` registering `FishingRodPrimitive` with custom procedural mesh generation in `BuildPrimitiveRod.cs` (tapered hazel wood shaft, woven twine guide rings, bone tip guide, and organic grip wrap).
  * Generated dedicated PBR textures (`T_PrimitiveRod_Wood_D.png`, `T_PrimitiveRod_Wood_N.png`, `T_PrimitiveRod_Bone_D.png`, `T_PrimitiveRod_Bone_N.png`) and embedded custom 256x256 inventory icon `icon_primitive_rod.png`.
  * Configured projectile velocity (22.0 m/s), 2.8s minimum draw duration, 20m maximum casting range, and 1.0 m/s retrieval velocity.

### Dynamic Line Tension Mini-Game
* **Tension Engine (`FishingLineState`)**:
  * Implemented `FishingLineState` component tracking real-time line tension $T \in [0.0, 1.0]$.
  * Harmony patches on `FishingFloat.Update` and `FishingFloat.UpdateLine` to evaluate fish struggle and rest cycles, angular velocity, and distance dampening.
  * Decoupled stamina drain from constant line reeling; hooked stamina consumption to tension resistance and rest phase reeling.
  * Patched line snap threshold ($T = 1.0$ held over 0.5s or casting past overcast buffer limit).

### Casting Meter & HUD Architecture
* **Fishing Tension & Casting HUD (`FishingTensionHud`)**:
  * Procedural uGUI canvas featuring synchronized tension gauge, dynamic casting meter, and active bait display box.
  * Implemented 1-2s safe draw timing with quadratic acceleration ($drawPercentage^2$) scaling from 3-5m tap casts to rod maximum range.
  * Added line break risk alert when casting exceeds safe distance threshold (+10-15m buffer).
  * Bound client configuration entries `HudHorizontalOffset` (-300px default) and `HudVerticalOffset` (-250px default).

### Quick Bait Switching & Input System
* **Bait Selection Pipeline (`BaitSelectionManager`)**:
  * Tracks equipped bait per fishing rod instance, queries player inventory for available baits, and auto-equips valid baits.
  * Input polling in `FishingTensionHud.Update` supports keyboard cycling via `SwitchBaitKey` (`KeyCode.G`, Shift+G for reverse) and gamepad cycling via `SwitchBaitGamepadButton` (`JoyRBumper` / `KeyCode.JoystickButton5`).
  * Input polling guarded against active chat focus and open modal menus.

### Dynamic KeyHints Integration
* **Context-Sensitive Fishing Hints (`KeyHintsUpdateHintsPatch`)**:
  * Harmony postfix on `KeyHints.UpdateHints` targeting both `Keyboard` and `Gamepad` hint hierarchies under `m_fishingHints`.
  * Clones hint elements into `Keyboard` (`BaitMeBruh_SwitchBaitHintKB`) and `Gamepad` (`BaitMeBruh_SwitchBaitHintGP`).
  * Automatically resolves active controller glyphs using `ZInput.instance.GetBoundKeyString("JoyRBumper")` (`<sprite="..." name="...">`) with fallback to `$KEY_RBumper` / `"RB"`.
  * Dynamically updates `Block` action text between localized strings: "Pull" (idle), "Strike" (bite cue), "Reel" (hooked catch, safe tension), and "Release" (high tension warning).

### Sensory Cues & Audio/Visual Feedback
* **Fishing Cue Orchestrator (`FishingCueManager`)**:
  * Centralized audio playback at player position (`owner.transform.position`), particle amplification (2.5x splash burst at float), and transient light beacon spawning (`TransientLightFader.cs`).
  * Harmony postfix on `FishingFloat.RPC_Nibble` to trigger bite cues and golden illumination around the bobber.
  * Harmony postfix on `FishingFloat.TryToHook` to trigger hook-set audio, splash bursts, water flash, and header banner.

### Autonomous Harvesting & Passive Traps
* **Passive Trap Mechanics (`PassiveTrap`)**:
  * Mono component managing fuel consumption, production cadence, holding capacity, and 20m territory proximity checks.
  * Registered `piece_bait_creel` (shallow water creel converting Neck Tails into basic bait), `piece_fishnet_coastal` (coastal water net), and `piece_fishnet_deep` (open ocean anchored net).
  * Implemented `NetKitManager.cs` registering portable deployable kits `ItemFishnetCoastal` and `ItemFishnetDeep` with `Floating` buoyancy physics and refund dismantling via Hammer.

### Recipe & Food Configuration Architecture
* **Factory Pattern & Configuration Synced Recipes**:
  * Implemented `AssetFactory.cs` and `ConfigurableRecipe.cs` with BepInEx synced settings for crafting station, min station level, craft amount, ingredients, and enable/disable toggles.
  * `BaitFactory.cs` registering 9 alternative regional biome bait recipes at Workbench and Cauldron without merchant or trophy restrictions.
  * `FoodFactory.cs` registering `TrollfishChowder`, whole-fish mead bases, Black Soup broth, campfire cooking conversions, and dynamic food/effect stat configurations.
  * Custom consumable `TrollfishChowder` with custom status effect `SE_TrollfishChowder` (+10 Sneak skill, 1200s duration) and custom 3D carved oak bowl drop model (`drop_trollfish_chowder`) compatible with table item stands.

### Seated Angling & Boat Trolling
* **Seafaring & Seated Fishing Patches**:
  * Harmony patches on `Player.UseHotbarItem` and `Humanoid.UseItem` permitting rod casting and reeling while attached to seats, benches, and rudders (`Player.IsAttached()`).
  * Implemented `ShipTrollingPatch` dynamically adjusting line length up to rod maximum distance while moving.

### Localization & Multi-Language Architecture
* **Native Embedded Localization**:
  * Embedded 34 JSON language files as assembly resources loaded via Jotunn `LocalizationManager`.
  * Full native translations across 34 official Valheim languages (English, German, French, Spanish, Italian, Dutch, Swedish, Norwegian, Danish, Finnish, Icelandic, Polish, Russian, Ukrainian, Czech, Slovak, Bulgarian, Romanian, Croatian, Serbian, Macedonian, Portuguese [BR/EU], Lithuanian, Greek, Turkish, Chinese [Simplified/Traditional], Japanese, Korean, Hindi, Thai, and Georgian).
