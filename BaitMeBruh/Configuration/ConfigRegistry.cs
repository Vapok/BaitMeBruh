using System;
using BepInEx.Configuration;
using UnityEngine;
using Vapok.Common.Abstractions;
using Vapok.Common.Managers.Configuration;

namespace BaitMeBruh.Configuration;

public class ConfigRegistry : ConfigSyncBase
{
    internal static ConfigEntry<bool> Enabled;
    public static ConfigEntry<float> HudHorizontalOffset;
    public static ConfigEntry<float> HudVerticalOffset;
    public static ConfigEntry<KeyCode> SwitchBaitKey;
    public static ConfigEntry<string> SwitchBaitGamepadButton;
    public static ConfigEntry<float> CreelProximityDistance;
    public static ConfigEntry<int> CreelBaitPerChum;
    public static ConfigEntry<float> CreelMinutesPerBait;
    public static ConfigEntry<int> CreelMaxCapacity;
    public static ConfigEntry<int> CoastalNetMaxCapacity;
    public static ConfigEntry<float> CoastalNetMinutesPerFish;
    public static ConfigEntry<int> DeepNetMaxCapacity;
    public static ConfigEntry<float> DeepNetMinutesPerFish;

    public static Waiting Waiter;

    public ConfigRegistry(IPluginInfo mod, bool enableLockedConfigs = false) : base(mod, enableLockedConfigs)
    {
        Waiter = new Waiting();

        InitializeConfigurationSettings();
    }

    public sealed override void InitializeConfigurationSettings()
    {
        if (_config == null)
            return;

        SyncedConfig("Server Settings", "Enable BaitMeBruh", true,
            new ConfigDescription("If enabled, enables BaitMeBruh features.",
                null, new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 1 }), ref Enabled);

        SyncedConfig("UI Settings", "HUD Horizontal Offset", -300.0f,
            new ConfigDescription("Horizontal pixel offset of the fishing tension and retrieval HUD relative to screen center. Negative values offset to the left.",
                null, new ConfigurationManagerAttributes { Order = 2 }), ref HudHorizontalOffset, synchronizedSetting: false);

        SyncedConfig("UI Settings", "HUD Vertical Offset", -250.0f,
            new ConfigDescription("Vertical pixel offset of the fishing tension and retrieval HUD relative to screen center. Negative values offset downward.",
                null, new ConfigurationManagerAttributes { Order = 3 }), ref HudVerticalOffset, synchronizedSetting: false);

        SyncedConfig("UI Settings", "Switch Bait Key", KeyCode.G,
            new ConfigDescription("Key to cycle through fishing bait types in inventory while holding a fishing rod before casting.",
                null, new ConfigurationManagerAttributes { Order = 4 }), ref SwitchBaitKey, synchronizedSetting: false);

        SyncedConfig("UI Settings", "Switch Bait Gamepad Button", "JoyRBumper",
            new ConfigDescription("Gamepad button name to cycle through fishing bait types while holding a fishing rod before casting.",
                null, new ConfigurationManagerAttributes { Order = 5 }), ref SwitchBaitGamepadButton, synchronizedSetting: false);

        SyncedConfig("Trap Settings", "Bait Creel Proximity Distance", 20.0f,
            new ConfigDescription("Minimum distance (in meters) required between Bait Creels before waters become overcrowded.",
                null, new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 4 }), ref CreelProximityDistance);

        SyncedConfig("Trap Settings", "Bait Produced Per Chum", 3,
            new ConfigDescription("Number of bait yields produced per Neck Tail added as chum to the Bait Creel.",
                null, new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 5 }), ref CreelBaitPerChum);

        SyncedConfig("Trap Settings", "Bait Creel Minutes Per Bait", 5.0f,
            new ConfigDescription("Real-world minutes required for the Bait Creel to produce one unit of bait.",
                null, new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 6 }), ref CreelMinutesPerBait);

        SyncedConfig("Trap Settings", "Bait Creel Max Capacity", 3,
            new ConfigDescription("Maximum number of bait units the Bait Creel can hold before needing to be harvested.",
                new AcceptableValueRange<int>(1, 100), new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 7 }), ref CreelMaxCapacity);

        SyncedConfig("Trap Settings", "Coastal Net Max Capacity", 2,
            new ConfigDescription("Maximum number of fish the Coastal Fish Net can hold before needing to be harvested.",
                new AcceptableValueRange<int>(1, 100), new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 8 }), ref CoastalNetMaxCapacity);

        SyncedConfig("Trap Settings", "Coastal Net Minutes Per Fish", 10.0f,
            new ConfigDescription("Real-world minutes required for the Coastal Fish Net to catch one fish.",
                new AcceptableValueRange<float>(0.5f, 120.0f), new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 9 }), ref CoastalNetMinutesPerFish);

        SyncedConfig("Trap Settings", "Deep-Sea Net Max Capacity", 20,
            new ConfigDescription("Maximum number of fish the Deep-Sea Anchored Net can hold before needing to be harvested.",
                new AcceptableValueRange<int>(1, 100), new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 10 }), ref DeepNetMaxCapacity);

        SyncedConfig("Trap Settings", "Deep-Sea Net Minutes Per Fish", 12.0f,
            new ConfigDescription("Real-world minutes required for the Deep-Sea Anchored Net to catch one fish.",
                new AcceptableValueRange<float>(0.5f, 120.0f), new ConfigurationManagerAttributes { IsAdminOnly = true, Order = 11 }), ref DeepNetMinutesPerFish);
    }
}

public class Waiting
{
    public void ConfigurationComplete(bool configDone)
    {
        if (configDone)
            StatusChanged?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler StatusChanged;
}
