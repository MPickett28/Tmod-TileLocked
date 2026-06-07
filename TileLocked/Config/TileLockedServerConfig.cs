using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace TileLocked.Configs
{
    public enum GridColorOptions
    {
        Red,
        Green,
        Blue,
        Yellow,
        Orange,
        Purple,
        Cyan,
        Magenta,
        White
    }
    
    // Server-side config because these settings affect gameplay,
    // world progression, pricing, and rewards.
    public class TileLockedServerConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        // =========================================================
        // Price Settings
        // =========================================================

        [Header("PriceSettings")]

        [DefaultValue(30)]
        [Range(1, 10000)]
        public int PriceIncreaseCopper { get; set; } = 30;


        // =========================================================
        // Reward Settings
        // =========================================================

        [Header("RewardSettings")]

        [DefaultValue(150)]
        [Range(0, 10000)]
        public int BossRewardTiles { get; set; } = 150;

        [DefaultValue(50)]
        [Range(0, 10000)]
        public int MiniBossRewardTiles { get; set; } = 50;

        [DefaultValue(25)]
        [Range(0, 10000)]
        public int AchievementRewardTiles { get; set; } = 25;

        [DefaultValue(5)]
        [Range(1, 100)]
        public int BestiaryEntriesPerReward {get; set;} = 5;

        [DefaultValue(1)]
        [Range(1, 100)]
        public int BestiaryRewardTiles {get; set;} =1;

        // =========================================================
        // Grid Colors
        // =========================================================

        [Header("GridColors")]

        // Locked tiles default to red.
        [DefaultValue(GridColorOptions.Red)]
        public GridColorOptions LockedTileColor { get; set; } = GridColorOptions.Red;

        // Hovered tiles default to green.
        [DefaultValue(GridColorOptions.Green)]
        public GridColorOptions HoveredTileColor { get; set; } = GridColorOptions.Green;
        
        // Grid lines default to yellow.
        [DefaultValue(GridColorOptions.Yellow)]
        public GridColorOptions GridLineColor { get; set; } = GridColorOptions.Yellow;
    }
}