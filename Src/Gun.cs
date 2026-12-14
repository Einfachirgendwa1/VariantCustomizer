using PluginConfig.API;

namespace VariantCustomizer;

public class Gun {
    internal readonly string Name;
    private readonly GunConfiguration? altGun;

    private readonly GunConfiguration mainGun = new();
    private readonly int weaponNumber;
    private ConfigPanel? alternateGunPanel;

    private ConfigPanel? mainGunPanel;

    public Gun(string name, int weaponNumber, bool hasAlt) {
        Name = name;
        this.weaponNumber = weaponNumber;
        altGun = hasAlt ? new GunConfiguration() : null;
    }

    internal bool UseCustomColors(bool visibleWithoutUnlock) {
        return visibleWithoutUnlock || GunColorController.Instance!.hasUnlockedColors[weaponNumber - 1];
    }

    public VariantConfiguration GetVariantConfig(int id, bool alternate) {
        return (alternate ? altGun! : mainGun).GetVariantConfig(id);
    }

    public GunColorPreset GetNormalColor(bool altVersion) {
        return altVersion switch {
            false => GunColorController.Instance!.currentColors[weaponNumber - 1],
            true  => GunColorController.Instance!.currentAltColors[weaponNumber - 1]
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