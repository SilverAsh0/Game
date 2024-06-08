public class TiledLight
{
    //需与GPU端同步，该数量过大时会导致Tile闪烁，
    //可以适当调小，避免单个Tile内灯光过多的闪烁
    public const int TILE_PIXEL_NUM_X = 64;
    public const int TILE_PIXEL_NUM_Y = 64;

    //单个Tile内最多光源数量，使用数组链表可摆脱此限制
    //也可以解决上述的闪烁问题
    public const int TILE_MAX_LIGHTCOUNT = 64;

    //Tiled Shading支持的最多光源数量
    public const int TILED_SHADING_MAX_LIGHTCOUNT = 1024;
}