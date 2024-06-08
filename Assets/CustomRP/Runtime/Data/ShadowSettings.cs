using UnityEngine;
using UnityEngine.Serialization;

public enum ShadowmapSize
{
    _256  = 256,
    _512  = 512,
    _1024 = 1024,
    _2048 = 2048,
    _4096 = 4096,
    _8192 = 8192
}

public enum SoftShadow
{
    None,
    PCF,
    VSM,
    PCSS, //修复PCSS在高分辨率以及低级级联处，阴影不明显的情况，包括pcf也有点，还是要广撒网
}

public enum PCFFilter
{
    None,
    PCF3x3,
    PCF5x5,
    PCF7x7,
    PCFRandom,
};

//soft的原理为根据距离混合当前级联和下一个级联的阴影
//dither的原理为使用噪声进行随机，根据噪声值的大小决定是当前级联还是下一个级联，避免采样两次的开销
public enum CascadeBlend
{
    None,
    Soft,
    Dither,
}

[System.Serializable]
public class ShadowSettings
{
    public ShadowmapSize shadowmapSize = ShadowmapSize._2048;

    public int maxShadowDistance = 100;

    public int cascadeCount = 4;

    public float cascadeRatio1 = 0.1f;
    public float cascadeRatio2 = 0.3f;
    public float cascadeRatio3 = 0.5f;

    public float constantBias = 0.1f;
    public float slopeBias    = 0.1f;
    public float normalBias   = 0.1f;

    public CascadeBlend cascadeBlend = CascadeBlend.None;

    //TODO：优化级联与距离的淡入淡出，目前的比较呆滞，URP的实现效果就不错
    public float distanceFade = 0.1f;
    public float cascadeFade  = 0.1f;

    //阴影的最大距离，目前软阴影仅支持MainLightShadowmap
    public SoftShadow softShadow;

    //如果想要pcf的效果比较显著，应该调小分辨率，比如1024
    public PCFFilter pcfFilter;

    //以分辨率为单位，
    //控制了BlockSearch的搜寻范围
    //以及PcfFilterSearch的搜寻范围
    public float softness = 2;
    public float falloff  = 0;
}