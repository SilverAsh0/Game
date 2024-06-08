#ifndef MATH_INCLUDE
#define MATH_INCLUDE 

float Square(float v)
{
    return v * v;
}

float SquareLength(float3 v)
{
    return v.x * v.x + v.y * v.y + v.z * v.z;
}

float SquareLength(float3 v1, float3 v2)
{
    return dot(v1 - v2, v1 - v2);
}

#endif


