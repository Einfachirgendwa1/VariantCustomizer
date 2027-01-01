using System.Diagnostics.CodeAnalysis;
using PluginConfig.API;
using UnityEngine;
using UnityEngine.UI;
using FloatField = PluginConfig.API.Fields.FloatField;

namespace VariantCustomizer.TransparentConfigMenu;

[SuppressMessage("ReSharper", "UnusedMember.Global")]
public class TransparentFloatField : FloatField {
    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        bool saveToConfig, bool createUi) : base(parentPanel, displayName, guid, defaultValue, saveToConfig, createUi) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        bool saveToConfig) : base(parentPanel, displayName, guid, defaultValue, saveToConfig) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue
    ) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        float minimumValue, float maximumValue, bool setToNearestValidValueOnUnvalidInput, bool saveToConfig,
        bool createUi) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue,
        minimumValue,
        maximumValue,
        setToNearestValidValueOnUnvalidInput,
        saveToConfig,
        createUi
    ) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        float minimumValue, float maximumValue, bool setToNearestValidValueOnUnvalidInput, bool saveToConfig) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue,
        minimumValue,
        maximumValue,
        setToNearestValidValueOnUnvalidInput,
        saveToConfig
    ) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        float minimumValue, float maximumValue, bool setToNearestValidValueOnUnvalidInput) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue,
        minimumValue,
        maximumValue,
        setToNearestValidValueOnUnvalidInput
    ) {
    }

    public TransparentFloatField(ConfigPanel parentPanel, string displayName, string guid, float defaultValue,
        float minimumValue, float maximumValue) : base(
        parentPanel,
        displayName,
        guid,
        defaultValue,
        minimumValue,
        maximumValue
    ) {
    }

    protected override GameObject CreateUI(Transform content) {
        GameObject obj = base.CreateUI(content);
        currentUi.fieldBg.color = new Color(0, 0, 0, 0);
        if (currentUi.transform.Find("InputField")?.GetComponent<Image>() is { } inputField) {
            inputField.color = new Color(0, 0, 0, 0);
        }
        else {
            Debug.LogError("Couldn't find InputField!");
        }

        return obj;
    }
}