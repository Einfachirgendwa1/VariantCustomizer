using PluginConfig.API;

namespace VariantCustomizer;

public class GunConfiguration(ConfigPanel parentPanel) {
    internal readonly VariantConfiguration[] Variants = [
        Variant(parentPanel, "Blue"),
        Variant(parentPanel, "Green"),
        Variant(parentPanel, "Red")
    ];


    private static VariantConfiguration Variant(ConfigPanel parentPanel, string color) => new(
        new ConfigPanel(parentPanel, $"{color} Variant", $"{parentPanel.guid}.{color.ToLower()}")
    );
}