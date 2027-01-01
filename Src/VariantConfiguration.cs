using System;
using PluginConfig.API;
using PluginConfig.API.Fields;
using PluginConfig.API.Functionals;
using UnityEngine;
using UnityEngine.UI;
using VariantCustomizer.TransparentConfigMenu;

namespace VariantCustomizer;

public class VariantConfiguration {
    private readonly GunColors color1;
    private readonly GunColors color2;
    private readonly GunColors color3;

    private bool backgroundPatch;

    public VariantConfiguration(ConfigPanel parentPanel) {
        ButtonField button = new(parentPanel, "Toggle Menu Background", $"{parentPanel.guid}.toggleBackground");
        button.onClick += ToggleBackground;

        color1 = Field(parentPanel, 1);
        color2 = Field(parentPanel, 2);
        color3 = Field(parentPanel, 3);
    }

    internal GunColorPreset GetColorPreset() => new(color1.Get(), color2.Get(), color3.Get());

    private static string HexFromColor(Color color) {
        return $"{Hex(color.r)}{Hex(color.g)}{Hex(color.b)}{Hex(color.a)}";

        string Hex(float f) {
            return Mathf.RoundToInt(f * 255f).ToString("X2");
        }
    }

    private static Color? ColorFromHex(string hex) {
        try {
            hex = hex.Replace("0x", "").Replace("#", "").Replace(" ", "");
            int r = Convert.ToByte(hex[..2], 16);
            int g = Convert.ToByte(hex[2..4], 16);
            int b = Convert.ToByte(hex[4..6], 16);
            int a = Convert.ToByte(hex.Length >= 8 ? hex[6..8] : "00", 16);

            return new Color(r / 255f, g / 255f, b / 255f, a / 255f);
        }
        catch (FormatException) {
            Debug.LogError("Couldn't paste form clipboard.");
            return null;
        }
    }

    private static GunColors Field(ConfigPanel parentPanel, int i) {
        TransparentColorField rgb = new(parentPanel, $"Color {i}", $"{parentPanel.guid}.color{i}", Color.white);
        TransparentFloatSliderField metal = new(
            parentPanel,
            "Metal",
            $"{parentPanel.guid}.metal{i}",
            new Tuple<float, float>(0, 255),
            0,
            0
        );

        ButtonArrayField buttons = new(
            parentPanel,
            $"{parentPanel.guid}.buttonArray",
            2,
            [0.5f, 0.5f],
            ["Copy", "Paste"]
        );

        rgb.onValueChange += e => {
            rgb.value = e.value;
            Patcher.ReloadColors();
        };

        metal.onValueChange += e => {
            metal.value = e.newNormalizedValue;
            Patcher.ReloadColors();
        };

        GunColors gunColors = new(rgb, metal);
        buttons.OnClickEventHandler(0).onClick += () => {
            GUIUtility.systemCopyBuffer = HexFromColor(gunColors.Get());
        };

        buttons.OnClickEventHandler(1).onClick += () => {
            if (ColorFromHex(GUIUtility.systemCopyBuffer) is not { } color) return;
            rgb.value = color;
            metal.value = color.a * 255f;
            Patcher.ReloadColors();
        };

        return gunColors;
    }

    private void ToggleBackground() {
        if (SettingsMenu.Components.SettingsMenu.Instance is not { } settingsMenu) return;
        if (!settingsMenu.TryGetComponent(out Image image1)) return;
        if (settingsMenu.transform.Find("Image")?.TryGetComponent(out Image image2) != true) return;

        foreach (Image image in new[] { image1, image2 }) {
            Color color = image.color;
            color.a = backgroundPatch switch {
                true  => 0.75f,
                false => 0.25f
            };

            image.color = color;
        }

        backgroundPatch = !backgroundPatch;
    }

    private record GunColors(ColorField Rgb, FloatSliderField Metal) {
        internal Color Get() {
            Color color = Rgb.value;
            color.a = Metal.value / 255f;

            return color;
        }
    }
}