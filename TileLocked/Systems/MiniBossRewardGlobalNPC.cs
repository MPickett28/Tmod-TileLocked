using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TileLocked.Systems
{
    // Detects mini-boss deaths.
    public class MiniBossRewardGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            switch (npc.type)
            {
                case NPCID.GoblinSummoner:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Goblin Summoner");
                    break;

                case NPCID.PirateCaptain:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Pirate Captain");
                    break;

                case NPCID.IceGolem:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Ice Golem");
                    break;

                case NPCID.SandElemental:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Sand Elemental");
                    break;

                case NPCID.Mothron:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Mothron");
                    break;

                case NPCID.Paladin:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Paladin");
                    break;

                case NPCID.MartianSaucerCore:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Martian Saucer");
                    break;

                case NPCID.WyvernHead:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Wyvern");
                    break;

                case NPCID.DD2DarkMageT1:
                case NPCID.DD2DarkMageT3:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Dark Mage");
                    break;

                case NPCID.DD2OgreT2:
                case NPCID.DD2OgreT3:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Ogre");
                    break;

                case NPCID.DD2Betsy:
                    MiniBossRewardSystem.TryGiveMiniBossReward("Betsy");
                    break;
            }
        }
    }
}