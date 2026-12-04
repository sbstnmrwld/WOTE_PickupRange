using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;

[BepInPlugin("pickuprange", "Pickup Range", "1.0.0")] // x-release-please-version
public class PickupRangePlugin : BaseUnityPlugin
{
    private static ConfigEntry<float> factor;

    private void Awake()
    {
        factor = Config.Bind("General", "Factor", 10f,
            new ConfigDescription(
                "Multiplies the pickup range of your character. 1 = original game. Restart the game to apply changes.",
                new AcceptableValueRange<float>(1f, 100f)));

        Type player = AccessTools.TypeByName("Player.PlayerActor");
        MethodInfo getter = player == null ? null : AccessTools.PropertyGetter(player, "AttractRadius");
        if (getter == null)
        {
            Logger.LogError("Player.PlayerActor.AttractRadius not found - the game was probably updated. Mod inactive.");
            return;
        }

        new Harmony("pickuprange").Patch(getter,
            postfix: new HarmonyMethod(typeof(PickupRangePlugin), "ScaleRadius"));
        Logger.LogInfo("Patched player pickup radius, factor " + factor.Value);
    }

    private static void ScaleRadius(ref float __result)
    {
        __result *= factor.Value;
    }
}
