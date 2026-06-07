using System.Collections.Generic;
using TileLocked.Configs;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace TileLocked.Systems
{
    // Tracks which mini-bosses have already rewarded free tiles.
    public class MiniBossRewardSystem : ModSystem
    {
        public static HashSet<string> RewardedMiniBosses = new();

        public override void OnWorldLoad()
        {
            RewardedMiniBosses.Clear();
        }

        public override void OnWorldUnload()
        {
            RewardedMiniBosses.Clear();
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["RewardedMiniBosses"] = new List<string>(RewardedMiniBosses);
        }

        public override void LoadWorldData(TagCompound tag)
        {
            RewardedMiniBosses.Clear();

            if (tag.ContainsKey("RewardedMiniBosses"))
            {
                foreach (string boss in tag.GetList<string>("RewardedMiniBosses"))
                {
                    RewardedMiniBosses.Add(boss);
                }
            }
        }

        // Gives a reward once per world.
        public static void TryGiveMiniBossReward(string miniBossName)
        {
            if (RewardedMiniBosses.Contains(miniBossName))
                return;

            RewardedMiniBosses.Add(miniBossName);

            GridWorldSystem.FreeTiles += ModContent.GetInstance<TileLockedServerConfig>().MiniBossRewardTiles;

            //Get mini-boss reward from config
            int reward = ModContent.GetInstance<TileLockedServerConfig>().MiniBossRewardTiles;

            GridWorldSystem.FreeTiles += reward;

            Main.NewText(
                $"+{reward} free tiles awarded for defeating {miniBossName}!",
                Microsoft.Xna.Framework.Color.DeepSkyBlue
            );
        }
    }
}