using System.Diagnostics.CodeAnalysis;
using PluginConfig.API;
using PluginConfig.API.Fields;
using UnityEngine;

namespace VariantCustomizer.TransparentConfigMenu;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
public class TransparentColorField : ColorField {
    public TransparentColorField(ConfigPanel parentPanel, string displayName, string guid, Color defaultValue,
        bool saveToConfig, bool createUi) : base(parentPanel, displayName, guid, defaultValue, saveToConfig, createUi) {
    }

    public TransparentColorField(ConfigPanel parentPanel, string displayName, string guid, Color defaultValue,
        bool saveToConfig) : base(parentPanel, displayName, guid, defaultValue, saveToConfig) {
    }

    public TransparentColorField(ConfigPanel parentPanel, string displayName, string guid, Color defaultValue) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue
    ) {
    }

    protected override GameObject CreateUI(Transform content) {
        GameObject obj = base.CreateUI(content);
        currentUi.fieldBg.color = new Color32(0, 0, 0, 0);
        return obj;
    }
}