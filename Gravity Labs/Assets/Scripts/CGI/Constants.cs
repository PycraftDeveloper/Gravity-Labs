public static class Constants
{
    public const string LANGUAGE_ENGLISH = "EN";
    public const string LANGUAGE_POLISH = "PL";

    public const int POWER_UP_NONE = 0;
    public const int POWER_UP_CAMERA_SHAKE = 1;
    public const int POWER_UP_SHIELD = 2;
    public const int POWER_UP_SPEED_CHANGE = 3;
    public const int POWER_UP_FACE_CHANGE = 4;

    public static readonly int[] POWER_UP_LIST = {
        POWER_UP_CAMERA_SHAKE,
        POWER_UP_SHIELD,
        POWER_UP_SPEED_CHANGE,
        POWER_UP_FACE_CHANGE
    };

    public static readonly string OBSTACLE_SPIKES = "spikes";
    public static readonly string OBSTACLE_BLOCKS = "blocks";
    public static readonly string OBSTACLE_CLOCKS = "clocks";
    public static readonly string OBSTACLE_SAWS = "saws";

    public static readonly string NO_OVERRIDE = "No Override";

    public static readonly string SHOP_TRAIL_ONE = "trail one";
    public static readonly string SHOP_TRAIL_TWO = "trail two";
    public static readonly string SHOP_TRAIL_THREE = "trail three";
    public static readonly string SHOP_TRAIL_FOUR = "trail four";

    public static readonly string SHOP_NO_TRAIL = "no trail";
}