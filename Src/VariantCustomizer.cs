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

    internal static readonly BoolField ModEnabled = new(Configurator.rootPanel, "Enabled", "enabled", true);

    internal static readonly BoolField AllowNotUnlocked = new(
        Configurator.rootPanel,
        "Circumvent having to buy custom colors",
        "allow_when_no_custom_colors",
        true
    );

    internal static readonly Gun[] Guns = {
        new("Revolver", 0, true),
        new("Shotgun", 1, true),
        new("Nailgun", 2, true),
        new("Railgun", 3, false),
        new("Rocket Launcher", 4, false)
    };


    static VariantCustomizer() {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        Configurator.SetIconWithURL($"file://{Path.Combine(modFolder, "icon.png")}");

        foreach (Gun gun in Guns) {
            gun.Subpanel(Configurator.rootPanel);
        }

        ModEnabled.onValueChange += prop => Patcher.SetActive(prop.value);
        Patcher.SetActive(ModEnabled.value);
    }
}