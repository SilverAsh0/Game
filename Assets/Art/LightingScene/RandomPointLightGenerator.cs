using System;
using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomPointLightGenerator : MonoBehaviour
{
    public static int                       lightCount = 128;
    public        CustomRenderPipelineAsset Asset;
    public static int                       num = 0;

    public class LightMovement
    {
        public Light   light;
        public Vector3 velocity;
    }

    private List<LightMovement> lightMovements = new List<LightMovement>();

    void Start()
    {
        lightMovements.Clear();
        num++;
        var root = transform;

        for (int i = 0; root && i < root.childCount; i++)
        {
            var child    = root.GetChild(i);
            var v        = Random.value * 5;
            var rad      = Random.value * Mathf.PI * 2;
            var velocity = new Vector3(Mathf.Cos(rad) * v, 0, Mathf.Sin(rad) * v);
            lightMovements.Add(new LightMovement() { light = child.GetComponent<Light>(), velocity = velocity });
        }
    }


    void Update()
    {
        foreach (var m in lightMovements)
        {
            var pos = m.light.transform.localPosition;
            pos += m.velocity * Time.deltaTime;
            if (pos.x < -40 || pos.x > 40 || pos.z < -40 || pos.z > 40)
            {
                m.velocity = -m.velocity;
            }
            else
            {
                m.light.transform.localPosition = pos;
            }
        }

        if (Asset.baseShadingPath == BaseShadingPath.Forward && Asset.highShadingPath == HighShadingPath.None)
        {
            Application.targetFrameRate = Random.Range(40, 80) / (num + 1);
        }
        else
        {
            num                         = 1;
            Application.targetFrameRate = 1000;
        }
    }

    [MenuItem("Test/Test")]
    public static void Generate()
    {
        var root = GameObject.Find("RootLights").transform;
        if (root)
        {
            DestroyImmediate(root.gameObject);
        }

        GameObject gameObject = new GameObject("RootLights");
        gameObject.AddComponent<RandomPointLightGenerator>();
        root          = gameObject.transform;
        root.position = Vector3.zero;
        Generate(root);
    }

    public static void Generate(Transform parent)
    {
        for (var i = 0; i < lightCount; i++)
        {
            var go    = new GameObject("Light_" + i);
            var light = go.AddComponent<Light>();
            light.transform.SetParent(parent);
            light.type      = LightType.Point;
            light.intensity = 5;
            light.color     = Random.ColorHSV(0, 1, 1, 1, 1, 1);
            light.range     = Random.Range(3.0f, 4.0f);
            light.transform.localPosition =
                new Vector3(Random.Range(-40f, 40f), Random.Range(1f, 2f), Random.Range(-40f, 40f));
        }
    }

    private void OnDestroy()
    {
        num--;
    }
}