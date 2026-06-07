using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TileLocked.Configs;

namespace TileLocked.Systems
{
    // Recreates safe Terraria-style achievements for TileLocked.
    // These do NOT depend on Steam achievements.
    // Each reward is claimed once per world.
    public class AchievementRewardSystem : ModSystem
    {
        private static HashSet<string> rewardedAchievements = new();

        public override void OnWorldLoad()
        {
            rewardedAchievements.Clear();
        }

        public override void OnWorldUnload()
        {
            rewardedAchievements.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["RewardedAchievements"] = new List<string>(rewardedAchievements);
        }

        public override void LoadWorldData(TagCompound tag)
        {
            rewardedAchievements.Clear();

            if (tag.ContainsKey("RewardedAchievements"))
            {
                foreach (string achievement in tag.GetList<string>("RewardedAchievements"))
                {
                    rewardedAchievements.Add(achievement);
                }
            }
        }

        // Gives achievement reward once per world.
        public static void TryReward(string achievementKey, string displayName)
        {
            if (rewardedAchievements.Contains(achievementKey))
                return;

            rewardedAchievements.Add(achievementKey);

            int reward = ModContent.GetInstance<TileLockedServerConfig>().AchievementRewardTiles;

            GridWorldSystem.FreeTiles += reward;

            Main.NewText(
                $"Achievement reward: +{reward} free tiles for {displayName}!",
                Color.LightGreen
            );
        }
    }
}