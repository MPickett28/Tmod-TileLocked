using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TileLocked.Items
{
    // A simple guidebook item that explains how to use the mod.
    public class TileLockedGuidebook : ModItem
    {

        // Use Terraria's normal Book texture so we don't need a custom PNG yet.
        public override string Texture => "Terraria/Images/Item_" + ItemID.Book;
        
        public override void SetStaticDefaults()
        {
            // DisplayName and Tooltip are usually handled by localization in newer tModLoader,
            // but this still works for quick testing in many setups.
        }

        public override void SetDefaults()
        {
            // Basic item size.
            Item.width = 28;
            Item.height = 30;

            // Makes it behave like a normal item.
            Item.maxStack = 1;
            Item.value = 0;
            Item.rare = ItemRarityID.Blue;

            // Lets the player use/right-click the item.
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.UseSound = SoundID.MenuOpen;
        }

        public override bool? UseItem(Player player)
        {
            Main.NewText("=== TileLocked Guidebook ===", Color.Gold);
            Main.NewText("Welcome to TileLocked! Here's how it works", Color.White);
            Main.NewText("To change default keybinds, open the settings menu and find controls, the keybinds will be at the bottom.", Color.White);
            Main.NewText("G: Toggle grid overlay.", Color.White);
            Main.NewText("H: Toggle free tile spending.", Color.White);
            Main.NewText("J: Toggle Touch Buy.", Color.White);
            Main.NewText("K: Safe teleport to nearest unlocked tile.", Color.White);
            Main.NewText("Hover tiles to see price and distance.", Color.White);
            Main.NewText("Left-click or drag to buy tiles.", Color.White);
            Main.NewText("Bosses, mini-bosses, and achievements give free tiles once per world.", Color.White);
            Main.NewText("You can edited the mod in the mod config in the settings menu", Color.White);

            return true;
        }

        public override void AddRecipes()
        {
            // Cheap recipe so players can remake the guidebook if they lose it.
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddIngredient(ItemID.Wood, 5);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}