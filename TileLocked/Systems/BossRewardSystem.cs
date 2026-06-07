using System.Collections.Generic;
using TileLocked.Configs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TileLocked.Players;

namespace TileLocked.Systems
{
    // Handles boss rewards for TileLocked.
    // Each boss can only reward free tiles once per world.
    public class BossRewardSystem : ModSystem
    {
        // Stores boss names/IDs that have already given rewards.
        private static HashSet<string> claimedBossRewards = new HashSet<string>();

        // Boss reward amount.
        private const int BossFreeTileReward = 150;

        // Saves which bosses have already given rewards.
        public override void SaveWorldData(TagCompound tag)
        {
            tag["ClaimedBossRewards"] = new List<string>(claimedBossRewards);
        }

        // Loads which bosses have already given rewards.
        public override void LoadWorldData(TagCompound tag)
        {
            claimedBossRewards.Clear();

            foreach (string bossKey in tag.GetList<string>("ClaimedBossRewards"))
            {
                claimedBossRewards.Add(bossKey);
            }
        }

        // Call this when a boss is defeated.
        public static void TryGiveBossReward(string bossKey)
        {
            // Do not reward the same boss twice.
            if (claimedBossRewards.Contains(bossKey))
                return;

            claimedBossRewards.Add(bossKey);

            Player player = Main.LocalPlayer;
            GridPlayer gridPlayer = player.GetModPlayer<GridPlayer>();

            int reward = ModContent.GetInstance<TileLockedServerConfig>().BossRewardTiles;
            
            GridWorldSystem.FreeTiles += reward;

            Main.NewText(
                $"Boss reward: +{BossFreeTileReward} free tiles! Total: {GridWorldSystem.FreeTiles}",
                Microsoft.Xna.Framework.Color.LimeGreen
            );
        }
    }
}