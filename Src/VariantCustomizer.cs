using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using PluginConfig.API;
using PluginConfig.API.Fields;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace VariantCustomizer;

[BepInPlugin(PluginGuid, "VariantCustomizer", "1.2.0")]
public class VariantCustomizer : BaseUnityPlugin {
    private const string PluginName = "Variant Customizer";
    private const string PluginGuid = "com.einfachirgendwa1.variantCustomizer";

    private static readonly int CustomColor1 = Shader.PropertyToID("_CustomColor1");
    private static readonly int CustomColor2 = Shader.PropertyToID("_CustomColor2");
    private static readonly int CustomColor3 = Shader.PropertyToID("_CustomColor3");

    internal static bool Dirty;

    private readonly PluginConfigurator config = PluginConfigurator.Create(PluginName, PluginGuid);

    private BoolField? allowNotUnlocked;
    private GameObject? currentWeaponCache;
    private Dictionary<Gun, List<GunId>>? gunIds;

    private Gun[] guns = { };
    private BoolField? modEnabled;

    private void Awake() {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        config.SetIconWithURL($"file://{Path.Combine(modFolder, "icon.png")}");

        modEnabled = new BoolField(config.rootPanel, "Enabled", "enabled", true);

        allowNotUnlocked = new BoolField(
            config.rootPanel,
            "Circumvent having to buy custom colors",
            "allow_when_no_custom_colors",
            true
        );

        guns = new[] {
            new Gun("Revolver", 1, true),
            new Gun("Shotgun", 2, true),
            new Gun("Nailgun", 3, true),
            new Gun("Railgun", 4, false),
            new Gun("Rocket Launcher", 5, false)
        };

        foreach (Gun gun in guns) {
            gun.Subpanel(config.rootPanel);
        }

        modEnabled.onValueChange += _ => Dirty = true;
        allowNotUnlocked.onValueChange += data => {
            Dirty = true;
            foreach (Gun gun in guns) {
                gun.UpdateVisibility(data.value);
            }
        };
    }


    private void Update() {
        if (GunControl.Instance is not { } gunControl) return;
        if (gunIds == null) {
            gunIds = GetGunIds();
            return;
        }

        GameObject currentWeapon = gunControl.currentWeapon;
        if (!currentWeapon || currentWeapon == currentWeaponCache && !Dirty) return;
        currentWeaponCache = currentWeapon;
        Dirty = false;

        GunColorGetter colorGetter = currentWeapon.GetComponentInChildren<GunColorGetter>();
        bool alternate = colorGetter && colorGetter.altVersion;

        Gun gun = guns[gunControl.currentSlotIndex - 1];
        bool useCustomColors = gun.UseCustomColors(allowNotUnlocked!.value) && modEnabled!.value;

        if (CurrentVariantIndex(gun, gunControl.currentWeapon) is not { } idx) {
            Debug.LogError($"Unknown Weapon: {gunControl.currentWeapon.name}");
            return;
        }

        VariantConfiguration variantConfig = gun.GetVariantConfig(idx, alternate);
        Renderer[] renderers = currentWeapon.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers) {
            GunColorPreset colors = useCustomColors ? variantConfig.GetColorPreset() : gun.GetNormalColor(alternate);

            MaterialPropertyBlock block = new();
            renderer.GetPropertyBlock(block);
            block.SetColor(CustomColor1, colors.color1);
            block.SetColor(CustomColor2, colors.color2);
            block.SetColor(CustomColor3, colors.color3);
            renderer.SetPropertyBlock(block);
        }
    }

    private Dictionary<Gun, List<GunId>> GetGunIds() {
        Dictionary<Gun, List<GunId>> result = guns.ToDictionary(gun => gun, _ => new List<GunId>());

        FieldInfo[] fields = typeof(GunSetter).GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (FieldInfo field in fields) {
            if (field.FieldType != typeof(AssetReference[])) continue;
            if ((AssetReference[])field.GetValue(GunSetter.Instance) is not { } references) continue;

            foreach (AssetReference asset in references) {
                if (AssetHelper.LoadPrefab(asset) is not { } prefab) continue;

                foreach (Gun gun in guns) {
                    if (!prefab.name.StartsWith(gun.Name)) continue;
                    result[gun].Add(new GunId(prefab.name));
                    break;
                }
            }
        }

        return result;
    }

    private int? CurrentVariantIndex(Gun gun, GameObject currentGun) {
        if (currentGun == null) throw new Exception("hi");
        if (gunIds == null) throw new Exception("b");
        if (currentGun.name == null) throw new Exception("c");

        if (gunIds[gun] == null) throw new Exception("e");
        for (int i = 0; i < gunIds![gun].Count; i++) {
            GunId thisGun = gunIds[gun][i];
            if (thisGun == null) throw new Exception("d");
            if (currentGun.name.Contains(thisGun.Name)) return i;
        }

        return null;
    }

    private record GunId(string Name) {
        internal readonly string Name = Name;
    }
}