using UnityEditor;
using UnityEngine;

public class SimpleLitShaderGUI : ShaderGUI
{
    private MaterialEditor     materialEditor;
    private Material           material;
    private MaterialProperty[] materialProperties;

    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        this.materialEditor     = materialEditor;
        this.materialProperties = properties;
        this.material           = materialEditor.target as Material;
        DrawSingleLineTexture("_BaseTex", "BaseTex");
        DrawSingleLineTexture("_NormalTex", "NormalTex", "_NORMALMAP");
        DrawFloatSlider("_NormalScale", "NormalScale", 0.01f, 5);
        DrawFloatSlider("_Smoothness",  "Shiniess",    0.01f, 1);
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
}