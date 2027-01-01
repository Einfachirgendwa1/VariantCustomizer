using System;
using PluginConfig.API;
using PluginConfig.API.Fields;
using PluginConfig.API.Functionals;
using UnityEngine;

namespace VariantCustomizer;

public class VariantConfiguration(ConfigPanel parentPanel) {
    private readonly GunColors color1 = Field(parentPanel, 1);
    private readonly GunColors color2 = Field(parentPanel, 2);
    private readonly GunColors color3 = Field(parentPanel, 3);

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
        ColorField rgb = new(parentPanel, $"Color {i}", $"{parentPanel.guid}.color{i}", Color.white);
        FloatSliderField metal = new(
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

    private record GunColors(ColorField Rgb, FloatSliderField Metal) {
        internal Color Get() {
            Color color = Rgb.value;
            color.a = Metal.value / 255f;

            return color;
        }
    }
}