#ifndef TILED_LIGHT_INCLUDED
#define TILED_LIGHT_INCLUDED

//一个Tile内最大数量的光源，这样定义会导致空间浪费
//可以通过数组链表+额外的Compact Pass进行
//用于Tiled Shading
#define TILED_SHADING_MAX_LIGHTCOUNT 1024
#define TILE_MAX_LIGHTCOUNT 64
#define THREAD_NUM_X 8
#define THREAD_NUM_Y 8
#define TILE_PIXEL_NUM_X 64
#define TILE_PIXEL_NUM_Y 64
#define THREAD_NUM  THREAD_NUM_X * THREAD_NUM_Y
#define TILE_PIXEL_NUM TILE_PIXEL_NUM_X * TILE_PIXEL_NUM_Y


//Camera数据，还有一部分数据位于Input中
//单位为Tile
//x为tilex方向大小，y为tiley方向大小，near处
//z为x方向数量，w为y方向数量
float4 _CameraTile;

//相机左下角
float4 _CameraLeftBottom;

StructuredBuffer<uint> _TiledLightCount;
StructuredBuffer<uint> _TiledLightIndex;

//Unity似乎有自己的想法，写了64但是创建得却不是导致报黄色提示
// float _TiledLightCountArray[TILE_MAX_NUM];
// float _TiledLightIndexArray[TILE_MAX_NUM * TILE_MAX_LIGHTCOUNT];

//全局共享数据
RWStructuredBuffer<uint> _RWTiledLightCount;
RWStructuredBuffer<uint> _RWTiledLightIndex;

#endif
