using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TileLocked.Systems
{
    // Detects when bosses die and sends that information to BossRewardSystem.
    public class BossRewardGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            // Ignore enemies that are not bosses.
            if (!npc.boss)
                return;

            // Pre-Hardmode bosses
            if (npc.type == NPCID.KingSlime)
                BossRewardSystem.TryGiveBossReward("KingSlime");

            if (npc.type == NPCID.EyeofCthulhu)
                BossRewardSystem.TryGiveBossReward("EyeOfCthulhu");

            if (npc.type == NPCID.EaterofWorldsHead)
                BossRewardSystem.TryGiveBossReward("EaterOfWorlds");

            if (npc.type == NPCID.BrainofCthulhu)
                BossRewardSystem.TryGiveBossReward("BrainOfCthulhu");

            if (npc.type == NPCID.QueenBee)
                BossRewardSystem.TryGiveBossReward("QueenBee");

            if (npc.type == NPCID.SkeletronHead)
                BossRewardSystem.TryGiveBossReward("Skeletron");

            if (npc.type == NPCID.Deerclops)
                BossRewardSystem.TryGiveBossReward("Deerclops");

            if (npc.type == NPCID.WallofFlesh)
                BossRewardSystem.TryGiveBossReward("WallOfFlesh");

            // Hardmode bosses
            if (npc.type == NPCID.QueenSlimeBoss)
                BossRewardSystem.TryGiveBossReward("QueenSlime");

            if (npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism)
                BossRewardSystem.TryGiveBossReward("TheTwins");

            if (npc.type == NPCID.TheDestroyer)
                BossRewardSystem.TryGiveBossReward("TheDestroyer");

            if (npc.type == NPCID.SkeletronPrime)
                BossRewardSystem.TryGiveBossReward("SkeletronPrime");

            if (npc.type == NPCID.Plantera)
                BossRewardSystem.TryGiveBossReward("Plantera");

            if (npc.type == NPCID.Golem)
                BossRewardSystem.TryGiveBossReward("Golem");

            if (npc.type == NPCID.DukeFishron)
                BossRewardSystem.TryGiveBossReward("DukeFishron");

            if (npc.type == NPCID.HallowBoss)
                BossRewardSystem.TryGiveBossReward("EmpressOfLight");

            if (npc.type == NPCID.CultistBoss)
                BossRewardSystem.TryGiveBossReward("LunaticCultist");

            if (npc.type == NPCID.MoonLordCore)
                BossRewardSystem.TryGiveBossReward("MoonLord");
        }
    }
}