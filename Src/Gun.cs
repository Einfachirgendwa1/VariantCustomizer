using PluginConfig.API;

namespace VariantCustomizer;

public class Gun {
    internal readonly string Name;
    internal readonly int WeaponNumber;
    private readonly GunConfiguration? altGun;

    private readonly GunConfiguration mainGun = new();
    private ConfigPanel? alternateGunPanel;

    private ConfigPanel? mainGunPanel;

    public Gun(string name, int weaponNumber, bool hasAlt) {
        Name = name;
        WeaponNumber = weaponNumber;
        altGun = hasAlt ? new GunConfiguration() : null;
    }

    internal bool UseCustomColors(bool visibleWithoutUnlock) {
        return visibleWithoutUnlock || GunColorController.Instance!.hasUnlockedColors[WeaponNumber];
    }

    public VariantConfiguration GetVariantConfig(int id, bool alternate) {
        return (alternate ? altGun! : mainGun).GetVariantConfig(id);
    }

    public GunColorPreset GetNormalColor(bool altVersion) {
        return altVersion switch {
            false => GunColorController.Instance!.currentColors[WeaponNumber],
            true  => GunColorController.Instance!.currentAltColors[WeaponNumber]
        };
    }

    public void Subpanel(ConfigPanel parentPanel) {
        mainGunPanel = new ConfigPanel(parentPanel, Name, Name);
        mainGun.Subpanel(mainGunPanel);

        if (altGun == null) return;
        alternateGunPanel = new ConfigPanel(parentPanel, $"{Name} (Alternate)", $"{Name}.alt");
        altGun.Subpanel(alternateGunPanel);
    }

    public void UpdateVisibility(bool visibleWithoutUnlock) {
        bool visible = UseCustomColors(visibleWithoutUnlock);

        mainGunPanel!.hidden = !visible;
        if (alternateGunPanel != null) {
            alternateGunPanel.hidden = !visible;
        }
    }
}