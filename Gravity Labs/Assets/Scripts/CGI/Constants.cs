public static class Constants
{
    public const string LANGUAGE_ENGLISH = "EN";
    public const string LANGUAGE_POLISH = "PL";

    public const int POWER_UP_NONE = 0;
    public const int POWER_UP_CAMERA_SHAKE = 1;
    public const int POWER_UP_SHIELD = 2;
    public const int POWER_UP_SPEED_CHANGE = 3;
    public const int POWER_UP_FACE_CHANGE = 4;
    public const int POWER_UP_FLIP_GRAVITY = 5;

    public static readonly int[] POWER_UP_LIST = {
        POWER_UP_CAMERA_SHAKE,
        POWER_UP_SHIELD,
        POWER_UP_SPEED_CHANGE,
        POWER_UP_FACE_CHANGE,
        POWER_UP_FLIP_GRAVITY
    };

    public static readonly string OBSTACLE_SPIKES = "spikes";
    public static readonly string OBSTACLE_BLOCKS = "blocks";
    public static readonly string OBSTACLE_CLOCKS = "clocks";
    public static readonly string OBSTACLE_SAWS = "saws";
    public static readonly string OBSTACLE_LASERS = "lasers";

    public static readonly string NO_OVERRIDE = "No Override";

    public static readonly string SHOP_TRAIL_ONE = "trail one"; // water
    public static readonly string SHOP_TRAIL_TWO = "trail two"; // fire
    public static readonly string SHOP_TRAIL_THREE = "trail three"; // dark
    public static readonly string SHOP_TRAIL_FOUR = "trail four"; // earth
    public static readonly string SHOP_TRAIL_FIVE = "trail five"; // electric
    public static readonly string SHOP_TRAIL_SIX = "trail six"; // cosmos
    public static readonly string SHOP_TRAIL_SEVEN = "trail seven"; // ice
    public static readonly string SHOP_TRAIL_EIGHT = "trail eight"; // nature
    public static readonly string SHOP_TRAIL_NINE = "trail nine"; // sound
    public static readonly string SHOP_TRAIL_TEN = "trail ten"; // void

    public static readonly string SHOP_NO_TRAIL = "no trail";

    public static readonly string SHOP_RED_SKIN = "red skin";
    public static readonly string SHOP_ORANGE_SKIN = "orange skin";
    public static readonly string SHOP_YELLOW_SKIN = "yellow skin";
    public static readonly string SHOP_GREEN_SKIN = "green skin";
    public static readonly string SHOP_BLUE_SKIN = "blue skin";
    public static readonly string SHOP_INDIGO_SKIN = "indigo skin";
    public static readonly string SHOP_VIOLET_SKIN = "violet skin";
    public static readonly string SHOP_RAINBOW_SKIN = "rainbow skin";

    public static readonly string AD_REVIVE = "ad revive";
    public static readonly string AD_BACK = "ad back";
    public static readonly string AD_REPLAY = "ad replay";
}