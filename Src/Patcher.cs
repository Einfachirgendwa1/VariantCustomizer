using System;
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
        Gun gun = Guns[__instance.weaponNumber - 1];
        if (!gun.UseCustomColors(AllowNotUnlocked.value)) return;

        if (__instance.GetComponentInParent<WeaponIcon>(true)?.weaponDescriptor is not { } desc) return;
        int id = (int)desc.variationColor;
        if (id > 2) return;

        GunColorPreset colors = gun.GetVariantConfig(id, __instance.altVersion).GetColorPreset();

        Renderer rend = GetField<Renderer>(__instance, "rend");
        MaterialPropertyBlock customColors = GetField<MaterialPropertyBlock>(__instance, "customColors");

        rend.materials = __instance.coloredMaterials;
        rend.GetPropertyBlock(customColors);
        customColors.SetColor(CustomColor1, colors.color1);
        customColors.SetColor(CustomColor2, colors.color2);
        customColors.SetColor(CustomColor3, colors.color3);
        rend.SetPropertyBlock(customColors);
    }

    // ReSharper disable once InconsistentNaming
    private static T GetField<T>(
        object obj,
        string name
    ) =>
        (T)(typeof(GunColorGetter).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(obj) ??
            throw new Exception($"Couldn't reflect on GunColorGetter.{name}"));
}