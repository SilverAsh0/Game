using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;


public class CustomLitShaderGUI : ShaderGUI
{
    private MaterialEditor     materialEditor;
    private Material           material;
    private MaterialProperty[] materialProperties;

    public enum WorkFlow
    {
        Metallic = 0,
        Specular = 1,
    }

    private WorkFlow workFlow;

    public string[] WorkFlowKeyWord =
    {
        "_METALLIC",
        "_SPECULAR",
    };

//bool showPresets = true;

// bool Clipping
// {
//     set => SetProperty("_Clipping", "_CLIPPING", value);
// }
//
// bool PremultiplyAlpha
// {
//     set => SetProperty("_PremulAlpha", "_PREMULTIPLY_ALPHA", value);
// }

    BlendMode SrcBlend
    {
        set => SetFloatProperty("_SrcBlend", (float)value);
    }

    BlendMode DstBlend
    {
        set => SetFloatProperty("_DstBlend", (float)value);
    }

    bool ZWrite
    {
        set => SetFloatProperty("_ZWrite", value ? 1f : 0f);
    }

    RenderQueue RenderQueue
    {
        set { material.renderQueue = (int)value; }
    }

    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        this.materialEditor     = materialEditor;
        this.materialProperties = properties;
        this.material           = materialEditor.target as Material;
        DrawWorkFlow();
        // showPresets = EditorGUILayout.Foldout(showPresets, "Presets", true);
        // if (showPresets)
        // {
        //     OpaquePreset();
        //     ClipPreset();
        //     FadePreset();
        //     TransparentPreset();
        // }
    }

    void DrawWorkFlow()
    {
        EditorGUI.BeginChangeCheck();
        workFlow = (WorkFlow)GetEnumProperty("_WorkFlow");
        workFlow = (WorkFlow)EditorGUILayout.EnumPopup("WorkFlow Mode", workFlow);
        SetEnumProperty("_WorkFlow", (int)workFlow);
        if (EditorGUI.EndChangeCheck())
        {
            for (int i = 0; i < WorkFlowKeyWord.Length; i++)
            {
                material.DisableKeyword(WorkFlowKeyWord[i]);
            }

            material.EnableKeyword(WorkFlowKeyWord[(int)workFlow]);
        }

        DrawSingleLineTexture("_BaseTex", "BaseTex");

        //DrawSingleLineTexture("_NormalTex", "NormalTex", "_NORMALMAP");
        //DrawFloatSlider("_NormalScale", "NormalScale", 0.01f, 5);
        switch (workFlow)
        {
            case WorkFlow.Metallic:
                DrawSingleLineTexture("_SpecularTex", "MetallicTex", "_Metallic");
                break;
            case WorkFlow.Specular:
                DrawSingleLineTexture("_SpecularTex", "SpecularTex", "_Specular");
                break;
        }

        DrawFloatSlider("_Metallic",   "Metallic",   0.01f, 1);
        DrawFloatSlider("_Smoothness", "Smoothness", 0.01f, 1);
    }

    void DrawSingleLineTexture(string propertyName, string text = null, string keyword = null)
    {
        if (text == null)
            text = propertyName;
        MaterialProperty property = FindProperty(propertyName, materialProperties, true);
        GUIContent       content  = new GUIContent(text, property.textureValue, text);
        materialEditor.TexturePropertySingleLine(content, property);
        if (keyword != null)
        {
            if (property.textureValue != null)
            {
                material.EnableKeyword(keyword);
            }
            else
            {
                material.DisableKeyword(keyword);
            }
        }
    }

    void DrawFloatSlider(string propertyName, string label, float minValue, float maxValue)
    {
        EditorGUI.indentLevel++;
        float value = GetFloatProperty(propertyName);
        value = EditorGUILayout.Slider(label, value, minValue, maxValue);
        SetFloatProperty(propertyName, value);
        EditorGUI.indentLevel--;
    }

    int GetEnumProperty(string name)
    {
        return FindProperty(name, materialProperties).intValue;
    }

    void SetEnumProperty(string name, int value)
    {
        FindProperty(name, materialProperties).intValue = value;
    }

    void SetIntProperty(string name, int value)
    {
        FindProperty(name, materialProperties).intValue = value;
    }

    float GetFloatProperty(string name)
    {
        return FindProperty(name, materialProperties).floatValue;
    }

    void SetFloatProperty(string name, float value)
    {
        FindProperty(name, materialProperties).floatValue = value;
    }

    void SetBoolProperty(string name, bool value)
    {
        SetFloatProperty(name, value ? 1f : 0f);
    }


    bool PresetButton(string name)
    {
        if (GUILayout.Button(name))
        {
            materialEditor.RegisterPropertyChangeUndo(name);
            return true;
        }

        return false;
    }

    void OpaquePreset()
    {
        if (PresetButton("Opaque"))
        {
            // Clipping = false;
            // PremultiplyAlpha = false;
            SrcBlend    = BlendMode.One;
            DstBlend    = BlendMode.Zero;
            ZWrite      = true;
            RenderQueue = RenderQueue.Geometry;
        }
    }

    void ClipPreset()
    {
        if (PresetButton("Clip"))
        {
            // Clipping = true;
            // PremultiplyAlpha = false;
            SrcBlend    = BlendMode.One;
            DstBlend    = BlendMode.Zero;
            ZWrite      = true;
            RenderQueue = RenderQueue.AlphaTest;
        }
    }

    void FadePreset()
    {
        if (PresetButton("Fade"))
        {
            // Clipping = false;
            // PremultiplyAlpha = false;
            SrcBlend    = BlendMode.SrcAlpha;
            DstBlend    = BlendMode.OneMinusSrcAlpha;
            ZWrite      = false;
            RenderQueue = RenderQueue.Transparent;
        }
    }

    void TransparentPreset()
    {
        if (PresetButton("Transparent"))
        {
            // Clipping = false;
            // PremultiplyAlpha = true;
            SrcBlend    = BlendMode.One;
            DstBlend    = BlendMode.OneMinusSrcAlpha;
            ZWrite      = false;
            RenderQueue = RenderQueue.Transparent;
        }
    }
}