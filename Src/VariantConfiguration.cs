using PluginConfig.API;
using PluginConfig.API.Fields;
using UnityEngine;

namespace VariantCustomizer;

public class VariantConfiguration(ConfigPanel parentPanel) {
    private readonly ColorField color1 = Field(parentPanel, 1);
    private readonly ColorField color2 = Field(parentPanel, 2);
    private readonly ColorField color3 = Field(parentPanel, 3);

    internal GunColorPreset GetColorPreset() => new(color1.value, color2.value, color3.value);

    private static ColorField Field(ConfigPanel parentPanel, int i) {
        ColorField field = new(parentPanel, $"Color {i}", $"{parentPanel.guid}.color{i}", Color.white);

        field.onValueChange += e => {
            field.value = e.value;

            if (GunColorController.Instance is not { } colorController) return;
            if (GunControl.Instance is not { } gc) return;

            colorController.UpdateGunColors();
            foreach (GunColorGetter getter in gc.currentWeapon.GetComponentsInChildren<GunColorGetter>()) {
                getter.UpdateColor();
            }
        };

        return field;
    }
}