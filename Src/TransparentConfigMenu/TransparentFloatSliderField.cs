using System;
using System.Diagnostics.CodeAnalysis;
using PluginConfig.API;
using PluginConfig.API.Fields;
using UnityEngine;

namespace VariantCustomizer.TransparentConfigMenu;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
public class TransparentFloatSliderField : FloatSliderField {
    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue, int roundDecimalPoints, bool saveToConfig,
        bool createUi) : base(
        parentPanel,
        displayName,
        guid,
        bounds,
        defaultValue,
        roundDecimalPoints,
        saveToConfig,
        createUi
    ) {
    }

    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue, int roundDecimalPoints, bool saveToConfig) : base(
        parentPanel,
        displayName,
        guid,
        bounds,
        defaultValue,
        roundDecimalPoints,
        saveToConfig
    ) {
    }

    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue, int roundDecimalPoints) : base(
        parentPanel,
        displayName,
        guid,
        bounds,
        defaultValue,
        roundDecimalPoints
    ) {
    }

    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue, bool saveToConfig, bool createUi) : base(
        parentPanel,
        displayName,
        guid,
        bounds,
        defaultValue,
        saveToConfig,
        createUi
    ) {
    }

    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue, bool saveToConfig) : base(
        parentPanel,
        displayName,
        guid,
        bounds,
        defaultValue,
        saveToConfig
    ) {
    }

    public TransparentFloatSliderField(ConfigPanel parentPanel, string displayName, string guid,
        Tuple<float, float> bounds, float defaultValue) : base(parentPanel, displayName, guid, bounds, defaultValue) {
    }

    protected override GameObject CreateUI(Transform content) {
        GameObject obj = base.CreateUI(content);
        currentUi.fieldBg.color = new Color(0, 0, 0, 0);
        return obj;
    }
}