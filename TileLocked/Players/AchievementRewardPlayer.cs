using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TileLocked.Systems;

namespace TileLocked.Players
{
    // Checks reliable player/world achievement-style conditions.
    // These are TileLocked achievements, not Steam achievements.
    public class AchievementRewardPlayer : ModPlayer
    {
        public override void PostUpdate()
        {
            CheckExplorationAchievements();
            CheckLifeManaAchievements();
            CheckEquipmentAchievements();
            CheckInventoryAchievements();
            CheckToolAchievements();
            CheckWeaponAchievements();
            CheckAccessoryAchievements();
            CheckWorldProgressionAchievements();
        }

        private void CheckExplorationAchievements()
        {
            if (Player.ZoneSkyHeight)
                AchievementRewardSystem.TryReward("INTO_ORBIT", "Into Orbit");

            if (Player.ZoneRockLayerHeight)
                AchievementRewardSystem.TryReward("ROCK_BOTTOM", "Rock Bottom");

            if (Player.ZoneUnderworldHeight)
                AchievementRewardSystem.TryReward("HELL_AND_BACK", "Hell and Back");

            if (Player.ZoneHallow)
                AchievementRewardSystem.TryReward("HALLOWED_BE_THY_NAME", "Hallowed Be Thy Name");

            if (Player.ZoneJungle)
                AchievementRewardSystem.TryReward("JUNGLE_EXPLORER", "Jungle Explorer");

            if (Player.ZoneDungeon)
                AchievementRewardSystem.TryReward("DUNGEON_EXPLORER", "Dungeon Explorer");

            if (Player.ZoneSnow)
                AchievementRewardSystem.TryReward("SNOW_EXPLORER", "Snow Explorer");

            if (Player.ZoneDesert)
                AchievementRewardSystem.TryReward("DESERT_EXPLORER", "Desert Explorer");

            if (Player.ZoneBeach)
                AchievementRewardSystem.TryReward("OCEAN_EXPLORER", "Ocean Explorer");

            if (Player.ZoneCorrupt)
                AchievementRewardSystem.TryReward("CORRUPTION_EXPLORER", "Enter the Corruption");

            if (Player.ZoneCrimson)
                AchievementRewardSystem.TryReward("CRIMSON_EXPLORER", "Enter the Crimson");
        }

        private void CheckLifeManaAchievements()
        {
            if (Player.statLifeMax >= 200)
                AchievementRewardSystem.TryReward("GET_A_LIFE", "Get a Life");

            if (Player.statLifeMax >= 400)
                AchievementRewardSystem.TryReward("MAXED_HEALTH", "Maxed Health");

            if (Player.statManaMax >= 200)
                AchievementRewardSystem.TryReward("STAR_POWER", "Star Power");
        }

        private void CheckEquipmentAchievements()
        {
            bool hasHelmet = !Player.armor[0].IsAir;
            bool hasChest = !Player.armor[1].IsAir;
            bool hasLegs = !Player.armor[2].IsAir;

            if (hasHelmet && hasChest && hasLegs)
                AchievementRewardSystem.TryReward("MATCHING_ATTIRE", "Matching Attire");

            // Any accessory equipped.
            for (int i = 3; i < 10; i++)
            {
                if (!Player.armor[i].IsAir)
                {
                    AchievementRewardSystem.TryReward("EQUIPPED_ACCESSORY", "Equipped Accessory");
                    break;
                }
            }

            // Any wings equipped.
            for (int i = 3; i < 10; i++)
            {
                if (!Player.armor[i].IsAir && Player.armor[i].wingSlot > 0)
                {
                    AchievementRewardSystem.TryReward("GET_WINGS", "Take Flight");
                    break;
                }
            }
        }

        private void CheckInventoryAchievements()
        {
            if (HasItem(ItemID.WorkBench))
                AchievementRewardSystem.TryReward("BENCHED", "Benched");

            if (HasItem(ItemID.IronAnvil) || HasItem(ItemID.LeadAnvil))
                AchievementRewardSystem.TryReward("HEAVY_METAL", "Heavy Metal");

            if (HasItem(ItemID.Furnace))
                AchievementRewardSystem.TryReward("HOT_STUFF", "Hot Stuff");

            if (HasItem(ItemID.Hellforge))
                AchievementRewardSystem.TryReward("HELLFORGE_FOUND", "Hellforge Found");

            if (HasItem(ItemID.MagicMirror) || HasItem(ItemID.IceMirror) || HasItem(ItemID.CellPhone))
                AchievementRewardSystem.TryReward("BLACK_MIRROR", "Black Mirror");

            if (HasItem(ItemID.PiggyBank))
                AchievementRewardSystem.TryReward("PIGGY_BANK", "Money Storage");

            if (HasItem(ItemID.Safe))
                AchievementRewardSystem.TryReward("SAFE_STORAGE", "Safe Storage");

            if (HasItem(ItemID.DefendersForge))
                AchievementRewardSystem.TryReward("DEFENDERS_FORGE", "Defender's Forge");

            if (HasItem(ItemID.VoidLens) || HasItem(ItemID.VoidVault))
                AchievementRewardSystem.TryReward("VOID_STORAGE", "Void Storage");

            if (HasItem(ItemID.LifeCrystal))
                AchievementRewardSystem.TryReward("LIFE_CRYSTAL_FOUND", "Life Crystal");

            if (HasItem(ItemID.LifeFruit))
                AchievementRewardSystem.TryReward("LIFE_FRUIT_FOUND", "Life Fruit");

            if (HasItem(ItemID.ManaCrystal))
                AchievementRewardSystem.TryReward("MANA_CRYSTAL_FOUND", "Mana Crystal");

            if (HasItem(ItemID.FallenStar))
                AchievementRewardSystem.TryReward("FALLEN_STAR_FOUND", "Fallen Star");

            if (HasItem(ItemID.GoldenKey))
                AchievementRewardSystem.TryReward("GOLDEN_KEY_FOUND", "Golden Key");

            if (HasItem(ItemID.ShadowKey))
                AchievementRewardSystem.TryReward("SHADOW_KEY_FOUND", "Shadow Key");

            if (HasItem(ItemID.Obsidian))
                AchievementRewardSystem.TryReward("OBSIDIAN_FOUND", "Obsidian Found");

            if (HasItem(ItemID.Hellstone))
                AchievementRewardSystem.TryReward("HELLSTONE_FOUND", "Hellstone Found");

            if (HasItem(ItemID.Meteorite))
                AchievementRewardSystem.TryReward("METEORITE_FOUND", "Meteorite Found");
        }

        private void CheckToolAchievements()
        {
            if (HasItem(ItemID.WoodenHammer) || HasItem(ItemID.IronHammer) || HasItem(ItemID.LeadHammer) ||
                HasItem(ItemID.GoldHammer) || HasItem(ItemID.PlatinumHammer))
            {
                AchievementRewardSystem.TryReward("STOP_HAMMER_TIME", "Stop! Hammer Time!");
            }

            if (HasItem(ItemID.NightmarePickaxe) || HasItem(ItemID.DeathbringerPickaxe))
                AchievementRewardSystem.TryReward("EVIL_PICKAXE", "Evil Pickaxe");

            if (HasItem(ItemID.MoltenPickaxe))
                AchievementRewardSystem.TryReward("MOLTEN_PICKAXE", "Molten Pickaxe");

            if (HasItem(ItemID.Pwnhammer))
                AchievementRewardSystem.TryReward("PWN_HAMMER", "Pwnhammer");

            if (HasItem(ItemID.Drax) || HasItem(ItemID.PickaxeAxe))
                AchievementRewardSystem.TryReward("HARDMODE_PICKAXE", "Hardmode Pickaxe");

            if (HasItem(ItemID.ChlorophytePickaxe))
                AchievementRewardSystem.TryReward("CHLOROPHYTE_PICKAXE", "Chlorophyte Pickaxe");

            if (HasItem(ItemID.Picksaw))
                AchievementRewardSystem.TryReward("PICKSAW", "Picksaw");
        }

        private void CheckWeaponAchievements()
        {
            if (HasItem(ItemID.EnchantedSword))
                AchievementRewardSystem.TryReward("ENCHANTED_SWORD", "Enchanted Sword");

            if (HasItem(ItemID.Starfury))
                AchievementRewardSystem.TryReward("STARFURY", "Starfury");

            if (HasItem(ItemID.NightsEdge))
                AchievementRewardSystem.TryReward("NIGHTS_EDGE", "Night's Edge");

            if (HasItem(ItemID.Excalibur))
                AchievementRewardSystem.TryReward("EXCALIBUR", "Excalibur");

            if (HasItem(ItemID.TrueNightsEdge))
                AchievementRewardSystem.TryReward("TRUE_NIGHTS_EDGE", "True Night's Edge");

            if (HasItem(ItemID.TrueExcalibur))
                AchievementRewardSystem.TryReward("TRUE_EXCALIBUR", "True Excalibur");

            if (HasItem(ItemID.TerraBlade))
                AchievementRewardSystem.TryReward("TERRA_BLADE", "Terra Blade");

            if (HasItem(ItemID.Zenith))
                AchievementRewardSystem.TryReward("ZENITH", "Zenith");

            if (HasItem(ItemID.Minishark))
                AchievementRewardSystem.TryReward("MINISHARK", "Minishark");

            if (HasItem(ItemID.Megashark))
                AchievementRewardSystem.TryReward("MEGASHARK", "Megashark");

            if (HasItem(ItemID.StarCannon))
                AchievementRewardSystem.TryReward("STAR_CANNON", "Star Cannon");
        }

        private void CheckAccessoryAchievements()
        {
            if (HasItem(ItemID.CloudinaBottle))
                AchievementRewardSystem.TryReward("CLOUD_IN_A_BOTTLE", "Cloud in a Bottle");

            if (HasItem(ItemID.HermesBoots))
                AchievementRewardSystem.TryReward("HERMES_BOOTS", "Hermes Boots");

            if (HasItem(ItemID.RocketBoots))
                AchievementRewardSystem.TryReward("ROCKET_BOOTS", "Rocket Boots");

            if (HasItem(ItemID.SpectreBoots))
                AchievementRewardSystem.TryReward("SPECTRE_BOOTS", "Spectre Boots");

            if (HasItem(ItemID.LightningBoots))
                AchievementRewardSystem.TryReward("LIGHTNING_BOOTS", "Lightning Boots");

            if (HasItem(ItemID.TerrasparkBoots))
                AchievementRewardSystem.TryReward("TERRASPARK_BOOTS", "Terraspark Boots");

            if (HasItem(ItemID.CobaltShield))
                AchievementRewardSystem.TryReward("COBALT_SHIELD", "Cobalt Shield");

            if (HasItem(ItemID.ObsidianShield))
                AchievementRewardSystem.TryReward("OBSIDIAN_SHIELD", "Obsidian Shield");

            if (HasItem(ItemID.AnkhShield))
                AchievementRewardSystem.TryReward("ANKH_SHIELD", "Ankh Shield");

            if (HasItem(ItemID.LuckyHorseshoe))
                AchievementRewardSystem.TryReward("LUCKY_BREAK", "Lucky Break");
        }

        private void CheckWorldProgressionAchievements()
        {
            if (Main.hardMode)
                AchievementRewardSystem.TryReward("HARDMODE_UNLOCKED", "Hardmode Unlocked");

            if (NPC.downedGoblins)
                AchievementRewardSystem.TryReward("GOBLIN_ARMY_DEFEATED", "Goblin Army Defeated");

            if (NPC.downedPirates)
                AchievementRewardSystem.TryReward("PIRATE_INVASION_DEFEATED", "Pirate Invasion Defeated");

            if (NPC.downedFrost)
                AchievementRewardSystem.TryReward("FROST_LEGION_DEFEATED", "Frost Legion Defeated");

            if (NPC.downedMartians)
                AchievementRewardSystem.TryReward("MARTIAN_MADNESS_DEFEATED", "Martian Madness Defeated");
        }

        private bool HasItem(int itemType)
        {
            for (int i = 0; i < Player.inventory.Length; i++)
            {
                if (Player.inventory[i].type == itemType)
                    return true;
            }

            return false;
        }
    }
}