using Terraria;
using Terraria.ModLoader;

namespace TileLocked.Systems
{
    // Detects killed enemy types and sends them to the Bestiary reward system.
    public class BestiaryRewardGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            BestiaryRewardSystem.TryRegisterNpc(npc);
        }
    }
}