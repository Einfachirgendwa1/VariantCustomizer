using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using static VariantCustomizer.VariantCustomizer;

namespace VariantCustomizer;

internal static class Patcher {
    private static readonly MethodBase UpdateColorMethod = AccessTools.Method(
        typeof(GunColorGetter),
        nameof(GunColorGetter.UpdateColor)
    );

    private static readonly HarmonyMethod UpdateColorPostfix = new(
        typeof(Patcher),
        nameof(Patch)
    );

    private static readonly int CustomColor1 = Shader.PropertyToID("_CustomColor1");
    private static readonly int CustomColor2 = Shader.PropertyToID("_CustomColor2");
    private static readonly int CustomColor3 = Shader.PropertyToID("_CustomColor3");


    private static readonly string[] Variants0 = ["Pierce", "Grenade", "Magnet", "Electric", "Freeze"];
    private static readonly string[] Variants1 = ["Ricochet", "Pump", "Overheat", "Harpoon", "Cannonball"];
    private static readonly string[] Variants2 = ["Twirl", "Saw", "Zapper", "Malicious", "Napalm"];

    private static bool isActive;
    private static readonly Harmony Harmony = new(PluginGuid);

    internal static void SetActive(bool newActive) {
        if (isActive == newActive) return;

        switch (newActive) {
            case true: Harmony.Patch(UpdateColorMethod, postfix: UpdateColorPostfix); break;
            case false: Harmony.Unpatch(UpdateColorMethod, HarmonyPatchType.Postfix, Harmony.Id); break;
        }

        isActive = newActive;
        ReloadColors();
    }

    internal static void ReloadColors() {
        if (GunColorController.Instance is not { } colorController) return;
        if (GunControl.Instance is not { } gc) return;

        colorController.UpdateGunColors();
        foreach (GunColorGetter getter in gc.currentWeapon.GetComponentsInChildren<GunColorGetter>()) {
            getter.UpdateColor();
        }
    }


    // ReSharper disable once InconsistentNaming
    private static void Patch(GunColorGetter __instance) {
        if (GunControl.Instance is not { } gc) return;

        Gun gun = Guns[gc.currentSlotIndex - 1];
        if (!gun.UseCustomColors(AllowNotUnlocked.value)) return;

        string name = gc.currentWeapon.name;
        if (CurrentVariantIndex(name) is not { } id) {
            Debug.LogError($"Unknown variant: {name}");
            return;
        }

        GunColorPreset colors = gun.GetVariantConfig(id, __instance.altVersion).GetColorPreset();

        FieldInfo rendInfo = GetField("rend");
        FieldInfo customColorsInfo = GetField("customColors");
        FieldInfo currentColorsInfo = GetField("currentColors");

        Renderer rend = (Renderer)rendInfo.GetValue(__instance);
        MaterialPropertyBlock customColors = (MaterialPropertyBlock)customColorsInfo.GetValue(__instance);

        rend.materials = __instance.coloredMaterials;
        rend.GetPropertyBlock(customColors);
        customColors.SetColor(CustomColor1, colors.color1);
        customColors.SetColor(CustomColor2, colors.color2);
        customColors.SetColor(CustomColor3, colors.color3);
        rend.SetPropertyBlock(customColors);

        currentColorsInfo.SetValue(__instance, colors);
    }

    private static int? CurrentVariantIndex(string currentGun) {
        if (Variants0.Any(currentGun.Contains)) return 0;
        if (Variants1.Any(currentGun.Contains)) return 1;
        if (Variants2.Any(currentGun.Contains)) return 2;

        return null;
    }

    // ReSharper disable once InconsistentNaming
    private static FieldInfo GetField(
        string name,
        BindingFlags bindingFlags = BindingFlags.NonPublic | BindingFlags.Instance
    ) =>
        typeof(GunColorGetter).GetField(name, bindingFlags) ??
        throw new Exception($"Couldn't reflect on GunColorGetter.{name}");
}