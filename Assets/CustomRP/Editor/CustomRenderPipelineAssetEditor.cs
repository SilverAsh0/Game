using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CustomRenderPipelineAsset))]
public class CustomRenderPipelineAssetEditor : Editor
{
    private CustomRenderPipelineAsset asset;

    private const float spaceLevel1 = 15f;

    private bool shadowFoldOut = true;

    public override void OnInspectorGUI()
    {
        asset = target as CustomRenderPipelineAsset;
        if (asset == null)
        {
            Debug.Log("Can't Find CustomRenderPipelineAsset!");
            return;
        }

        DrawShadingPath();

        if (FoldOut(ref shadowFoldOut, nameof(ShadowSettings)))
            DrawShadow();

        serializedObject.ApplyModifiedProperties();
    }

    public void DrawShadingPath()
    {
        asset.baseShadingPath = EnumPopup("BaseShadingPath", asset.baseShadingPath);

        asset.highShadingPath = EnumPopup("HighShadingPath", asset.highShadingPath);
    }

    public void DrawShadow()
    {
        ShadowSettings shadow = asset.shadowsSettings;

        EditorGUI.indentLevel++;
        shadow.maxShadowDistance = IntSlider("MaxShadowDistance", shadow.maxShadowDistance, 1, 500);
        shadow.shadowmapSize     = EnumPopup("ShadowmapSize", shadow.shadowmapSize);
        shadow.cascadeCount      = IntSlider("CascadeCount", shadow.cascadeCount, 1, 4);
        EditorGUI.indentLevel++;

        switch (shadow.cascadeCount)
        {
            case 1:
                break;
            case 2:
                shadow.cascadeRatio1 = FloatSlider("CascadeRatio1", shadow.cascadeRatio1,
                                                   0.01f,           shadow.cascadeRatio2 - 0.01f);
                break;
            case 3:
                shadow.cascadeRatio1 = FloatSlider("CascadeRatio1", shadow.cascadeRatio1,
                                                   0.01f,           shadow.cascadeRatio2 - 0.01f);
                shadow.cascadeRatio2 = FloatSlider("CascadeRatio2",              shadow.cascadeRatio2,
                                                   shadow.cascadeRatio1 + 0.01f, shadow.cascadeRatio3 - 0.01f);
                break;
            case 4:
                shadow.cascadeRatio1 = FloatSlider("CascadeRatio1", shadow.cascadeRatio1,
                                                   0.01f,           shadow.cascadeRatio2 - 0.01f);
                shadow.cascadeRatio2 = FloatSlider("CascadeRatio2",              shadow.cascadeRatio2,
                                                   shadow.cascadeRatio1 + 0.01f, shadow.cascadeRatio3 - 0.01f);
                shadow.cascadeRatio3 = FloatSlider("CascadeRatio3",              shadow.cascadeRatio3,
                                                   shadow.cascadeRatio2 + 0.01f, 1);
                break;
        }

        EditorGUI.indentLevel--;
        shadow.softShadow = EnumPopup("SoftShadow", shadow.softShadow);

        EditorGUI.indentLevel++;

        switch (shadow.softShadow)
        {
            case SoftShadow.None:
                break;
            case SoftShadow.PCF:
                shadow.pcfFilter = EnumPopup("PCFFilter", shadow.pcfFilter);
                break;
            case SoftShadow.PCSS:
                shadow.softness = FloatSlider("Softness", shadow.softness, 1, 10);
                break;
            default:
                break;
        }

        EditorGUI.indentLevel--;

        EditorGUI.indentLevel--;
    }


    #region HelpFunction

    public bool FoldOut(ref bool value, string label)
    {
        value = EditorGUILayout.Foldout(value, label);
        return value;
    }

    public void DefaultHorizontalSpace(Action action)
    {
        BeginHorizontalSpace();
        action();
        EndHorizontalSpace();
    }

    public void BeginHorizontalSpace(float level = spaceLevel1)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space(level, false);
    }

    public void EndHorizontalSpace()
    {
        EditorGUILayout.EndHorizontal();
    }

    public float FloatSlider(string label, float input, float minValue, float maxValue)
    {
        return EditorGUILayout.Slider(label, input, minValue, maxValue);
    }

    public int IntSlider(string label, int input, int minValue, int maxValue)
    {
        return EditorGUILayout.IntSlider(label, input, minValue, maxValue);
    }


    public T EnumPopup<T>(string label, T input) where T : Enum
    {
        return (T)EditorGUILayout.EnumPopup(label, input);
    }

    public bool Toggle(string label, bool input)
    {
        return EditorGUILayout.Toggle(label, input);
    }

    #endregion
}