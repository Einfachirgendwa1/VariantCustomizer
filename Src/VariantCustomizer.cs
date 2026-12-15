using System.IO;
using System.Reflection;
using BepInEx;
using PluginConfig.API;
using PluginConfig.API.Fields;

namespace VariantCustomizer;

[BepInPlugin(PluginGuid, "VariantCustomizer", "1.2.0")]
public class VariantCustomizer : BaseUnityPlugin {
    private const string PluginName = "Variant Customizer";
    internal const string PluginGuid = "com.einfachirgendwa1.variantCustomizer";

    private static readonly PluginConfigurator Configurator = PluginConfigurator.Create(PluginName, PluginGuid);
    private static readonly BoolField ModEnabled = new(Configurator.rootPanel, "Enabled", "enabled", true);

    internal static readonly Gun[] Guns;
    internal static readonly BoolField AllowNotUnlocked = new(
        Configurator.rootPanel,
        "Circumvent having to buy custom colors",
        "allow_when_no_custom_colors",
        true
    );


    static VariantCustomizer() {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        Configurator.SetIconWithURL($"file://{Path.Combine(modFolder, "icon.png")}");

        Guns = [
            new Gun(Configurator.rootPanel, 0, "Revolver", "Slab Revolver"),
            new Gun(Configurator.rootPanel, 1, "Shotgun", "Jackhammer"),
            new Gun(Configurator.rootPanel, 2, "Nailgun", "Sawblade Launcher"),
            new Gun(Configurator.rootPanel, 3, "Railgun"),
            new Gun(Configurator.rootPanel, 4, "Rocket Launcher")
        ];

        ModEnabled.onValueChange += prop => Patcher.SetActive(prop.value);
        AllowNotUnlocked.onValueChange += prop => {
            foreach (Gun gun in Guns) {
                gun.UpdateVisibility(prop.value);
            }
        };

        Patcher.SetActive(ModEnabled.value);
    }
}