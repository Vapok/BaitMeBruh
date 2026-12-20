# 1.0.8 - Deep-Sea Net Capacity & Trap Settings
* **Deep-Sea Anchored Net**: Increased default holding capacity from 2 to 20 fish and adjusted catch time to 12 minutes per fish (4 hours to fill a full 5-bait load).
* **Trap Config Options**: Added server-synced config settings to adjust max capacity for Bait Creels, Coastal Fish Nets, and Deep-Sea Anchored Nets, as well as catch times for both fish nets. Existing placed traps pick up config changes automatically.
* **Hover & Offline Catch Fixes**: Traps holding more than one kind of fish now display generic "Fish" in hover text instead of only the first fish caught. Traps left alone for more than 24 hours now cap offline catch time at 24 hours instead of giving zero fish.
* **Tutorial Text**: Updated Hugin's Deep-Sea Net tutorial across all 34 languages to remove the old 2-fish limit mention.

# 1.0.7 - Store Packaging & Dependency Alignment
* **Compatibility**: Updated internal dependencies and store build packaging.

# 1.0.6 - Valheim 1.0.32 Update & Dependency Alignment
* **Compatibility**: Updated Jotunn to 2.30.3 and dependencies for Valheim 1.0.32 stability.

# 1.0.5 - Glowfin Eitr Mead Recipe Fix & Valheim 1.0.30 Update
* **Glowfin Eitr Mead Recipe**: Fixed the default Magecap ingredient prefab name so the Glowfin Eitr Mead Base recipe resolves cleanly at the Cauldron.
* **Compatibility**: Updated dependencies for Valheim 1.0.30.

# 1.0.4 - Valheim 1.0.21 Update & Dependency Alignment
* **Documentation**: Added AI transparency audit disclosure to README.
* **Compatibility**: Updated dependencies for Valheim 1.0.21 and BepInEx 5.4.2360.

# 1.0.3 - Item Stand Display & Dependency Updates
* **Item Stands**: Fixed an issue where placed food items were not aligned or positioned correctly on horizontal item stands.
* **Compatibility**: Updated internal dependencies for stability and Valheim 1.0.20 compatibility.

# 1.0.2 - Dependency Updates & Stability
* Updated internal dependencies for stability.

# 1.0.1 - Recipe & README Fixes
* Fixed Deep-Sea Anchored Net Kit recipe to fit within the crafting station window.
* Corrected Swamp Fish Broth and Heavy Fishing Bait recipes in the README.
* Updated Primitive Fishing Rod icon in the README.

# 1.0.0 - Initial Release
* Added Primitive Fishing Rod craftable at Workbench level 1 with custom model and icon.
* Added dynamic line tension system replacing flat stamina drain.
* Added casting gauge with distance readout and tap casting.
* Added quick bait switching with G (keyboard) or Right Bumper (gamepad).
* Added dynamic in-game key hints for keyboard and gamepad.
* Added audio, splash, and strike banner cues when fish bite.
* Added seated fishing and boat trolling support.
* Added Bait Creels and passive Coastal and Deep-Sea Fish Nets.
* Added recipes to craft all biome baits at the Workbench and Cauldron.
* Added roasted fish cooking over campfires and Trollfish Chowder at the Cauldron.
* Added translations for all 34 supported languages.
* Added comprehensive configuration options for all mod features.
* Built against Jotunn 2.30.2 and internal dependencies for stability.
