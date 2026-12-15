using PluginConfig.API;

namespace VariantCustomizer;

public class Gun {
    private readonly GunConfiguration? altGun;
    private readonly ConfigPanel? altGunPanel;
    private readonly GunConfiguration mainGun;
    private readonly ConfigPanel mainGunPanel;

    private readonly int weaponNumber;

    public Gun(ConfigPanel parentPanel, int weaponNumber, string name) {
        this.weaponNumber = weaponNumber;

        mainGunPanel = new ConfigPanel(parentPanel, name, name);
        mainGun = new GunConfiguration(mainGunPanel);
    }

    public Gun(ConfigPanel parentPanel, int weaponNumber, string name, string altName) : this(
        parentPanel,
        weaponNumber,
        name
    ) {
        altGunPanel = new ConfigPanel(parentPanel, altName, $"{name}.alt");
        altGun = new GunConfiguration(altGunPanel);
    }


    internal bool UseCustomColors(bool visibleWithoutUnlock) =>
        visibleWithoutUnlock || GunColorController.Instance!.hasUnlockedColors[weaponNumber];

    public VariantConfiguration GetVariantConfig(int id, bool alternate) =>
        (alternate ? altGun! : mainGun).Variants[id];

    public void UpdateVisibility(bool visibleWithoutUnlock) {
        bool visible = UseCustomColors(visibleWithoutUnlock);

        mainGunPanel.hidden = !visible;
        if (altGunPanel != null) {
            altGunPanel.hidden = !visible;
        }
    }
}