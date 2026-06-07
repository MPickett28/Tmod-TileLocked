using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using TileLocked.Players;

namespace TileLocked.Systems
{
    // Draws a small HUD while the grid overlay is open.
    public class GridHudSystem : ModSystem
    {
        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            // Make sure the player exists.
            if (!player.active)
                return;

            GridPlayer gridPlayer = player.GetModPlayer<GridPlayer>();

            // Only show HUD when the grid overlay is turned on.
            if (!gridPlayer.ShowGridOverlay)
                return;

            DrawHud(spriteBatch, gridPlayer);
        }

        // Draws the free tile count and free tile spending status.
        private void DrawHud(SpriteBatch spriteBatch, GridPlayer gridPlayer)
        {
            string text =
                "TileLocked\n" +
                $"Free Tiles: {GridWorldSystem.FreeTiles}\n" +
                $"Use Free Tiles: {(GridWorldSystem.UseFreeTiles ? "ON" : "OFF")}\n"+ 
                $"Touch Buy: {(gridPlayer.TouchBuyEnabled ? "ON" : "OFF")}";

            Vector2 position = new Vector2(20, 80);

            Utils.DrawBorderString(
                spriteBatch,
                text,
                position,
                Color.White
            );
        }
    }
}