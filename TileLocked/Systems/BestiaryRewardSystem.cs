using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TileLocked.Configs;

namespace TileLocked.Systems
{
    // Rewards free tiles for discovering/killing new enemy types.
    // This acts like a Bestiary reward system without relying on Steam achievements.
    public class BestiaryRewardSystem : ModSystem
    {
        // Stores NPC types that have already counted toward rewards in this world.
        private static HashSet<int> discoveredNpcTypes = new HashSet<int>();

        // Stores how many reward milestones have already paid out.
        private static int rewardedMilestones = 0;

        public override void OnWorldLoad()
        {
            discoveredNpcTypes.Clear();
            rewardedMilestones = 0;
        }

        public override void OnWorldUnload()
        {
            discoveredNpcTypes.Clear();
            rewardedMilestones = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["DiscoveredNpcTypes"] = new List<int>(discoveredNpcTypes);
            tag["RewardedBestiaryMilestones"] = rewardedMilestones;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            discoveredNpcTypes.Clear();

            if (tag.ContainsKey("DiscoveredNpcTypes"))
            {
                foreach (int npcType in tag.GetList<int>("DiscoveredNpcTypes"))
                {
                    discoveredNpcTypes.Add(npcType);
                }
            }

            rewardedMilestones = tag.ContainsKey("RewardedBestiaryMilestones")
                ? tag.GetInt("RewardedBestiaryMilestones")
                : 0;
        }

        // Called when a new NPC type should count toward Bestiary rewards.
        public static void TryRegisterNpc(NPC npc)
        {
            // Ignore invalid NPCs.
            if (npc == null || npc.type <= 0)
                return;

            // Ignore friendly NPCs/town NPCs.
            if (npc.friendly || npc.townNPC)
                return;

            // Ignore critters.
            if (npc.CountsAsACritter)
                return;

            // Ignore target dummies and non-combat weird entries.
            if (npc.lifeMax <= 5)
                return;

            // If this NPC type was already counted, do nothing.
            if (discoveredNpcTypes.Contains(npc.type))
                return;

            discoveredNpcTypes.Add(npc.type);

            CheckRewardMilestone();
        }

        // Checks whether the player has reached another 5-entry reward milestone.
        private static void CheckRewardMilestone()
        {
            TileLockedServerConfig config = ModContent.GetInstance<TileLockedServerConfig>();

            int entriesPerReward = config.BestiaryEntriesPerReward;
            int rewardTiles = config.BestiaryRewardTiles;

            if (entriesPerReward <= 0 || rewardTiles <= 0)
                return;

            int earnedMilestones = discoveredNpcTypes.Count / entriesPerReward;

            int milestonesToPay = earnedMilestones - rewardedMilestones;

            if (milestonesToPay <= 0)
                return;

            int totalReward = milestonesToPay * rewardTiles;

            GridWorldSystem.FreeTiles += totalReward;
            rewardedMilestones = earnedMilestones;

            Main.NewText(
                $"Bestiary reward: +{totalReward} free tile(s)! " +
                $"{discoveredNpcTypes.Count} unique enemies discovered.",
                Color.LightSkyBlue
            );
        }
    }
}