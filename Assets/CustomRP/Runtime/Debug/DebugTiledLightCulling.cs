using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugTiledLightCulling : MonoBehaviour
{
    private const int TILE_PIXEL_NUM_X = 256;
    private const int TILE_PIXEL_NUM_Y = 256;

    private List<int> tileLightCount;
    private List<int> tileLightIndex;

    private void OnDrawGizmos()
    {
        Camera camera = Camera.main;
#if UNITY_EDITOR
        int   tileNumX  = Mathf.CeilToInt((float)camera.pixelWidth  / TILE_PIXEL_NUM_X);
        int   tileNumY  = Mathf.CeilToInt((float)camera.pixelHeight / TILE_PIXEL_NUM_Y);
        int   tileCount = tileNumX * tileNumY;
        float near      = camera.nearClipPlane;
        float far       = camera.farClipPlane;
        float aspect    = camera.aspect;
        //unity使用垂直fov
        float fov2   = camera.fieldOfView              / 2;
        float height = Mathf.Tan(Mathf.Deg2Rad * fov2) * near * 2;
        float width  = height                          * aspect;

        float tileWidth  = width  / ((float)camera.pixelWidth  / TILE_PIXEL_NUM_X);
        float tileHeight = height / ((float)camera.pixelHeight / TILE_PIXEL_NUM_Y);

        Vector3 X = Vector3.zero;
        Vector3 Y = Vector3.zero;
        for (int i = 0; i < tileNumX * tileNumY; i++)
        {
            int x = i % tileNumX;
            int y = i / tileNumX;

            X = x * tileWidth  * Vector3.right;
            Y = y * tileHeight * Vector3.up;
            Vector3 xDir = tileWidth  * Vector3.right;
            Vector3 yDir = tileHeight * Vector3.up;

            Vector3 leftBottomNear = new Vector3(-width / 2, -height / 2, -near);

            leftBottomNear = leftBottomNear + X + Y;

            Vector4 nearPoint = leftBottomNear + xDir + yDir;
            nearPoint.w = 1;
            Vector4 farPoint = nearPoint * far / near;
            farPoint.w = 1;

            Vector3 worldNearPoint = camera.cameraToWorldMatrix * nearPoint;
            Vector3 worldFarPoint  = camera.cameraToWorldMatrix * farPoint;

            Vector3   point      = leftBottomNear;
            Vector4[] nearPlanes = new Vector4[4];
            nearPlanes[0] = point;
            nearPlanes[1] = point + xDir;
            nearPlanes[2] = point + xDir + yDir;
            nearPlanes[3] = point + yDir;

            Vector3
                position = new Vector3(6.226768f, 1.870305f,
                                       24.07313f); //GameObject.Find("Point Light").transform.position;
            Vector4 pointLight = new Vector4(position.x, position.y, position.z, 1);
            pointLight   = camera.worldToCameraMatrix * pointLight;
            pointLight.w = 10;
            bool result = IntersectPointLight(nearPlanes, pointLight);
            if (result)
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.white;
            }


            Gizmos.DrawLine(worldNearPoint, worldFarPoint);
        }
#endif
    }


    bool SphereIntersectPlane(Vector3 point1, Vector3 point2, Vector4 sphere)
    {
        Vector3 normal = Vector3.Normalize(Vector3.Cross(point1, point2));
        float   dis    = Vector3.Dot(sphere, normal);
        return dis < sphere.w;
    }

    bool IntersectPointLight(Vector4[] nearPlanes, Vector4 pointLight)
    {
        float   tileMinDepth1 = 0;
        float   tileMaxDepth1 = 1;
        Vector2 nearAndFar    = new Vector2(1, 100);
        //将深度拉到正常
        tileMinDepth1 *= (nearAndFar.y - nearAndFar.x);
        tileMaxDepth1 *= (nearAndFar.y - nearAndFar.x);
        tileMinDepth1 += nearAndFar.x;
        tileMaxDepth1 += nearAndFar.x;

        //进行保守平面检测
        //先进行near与far
        //z轴投影位于near和far内
        float depth = pointLight.z;
        //未通过near和far的测试
        if (depth < tileMinDepth1 - pointLight.w && depth > tileMaxDepth1 + pointLight.w)
        {
            return false;
        }

        //然后四个侧面的判断
        //逆时针顺序，向外为正方向
        return SphereIntersectPlane(nearPlanes[0], nearPlanes[1], pointLight)
            && SphereIntersectPlane(nearPlanes[1], nearPlanes[2], pointLight)
            && SphereIntersectPlane(nearPlanes[2], nearPlanes[3], pointLight)
            && SphereIntersectPlane(nearPlanes[3], nearPlanes[0], pointLight);
    }
}