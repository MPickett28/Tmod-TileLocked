using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TileLocked.Configs;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using TileLocked.Players;

namespace TileLocked.Systems
{
    // Responsible for drawing the tile grid overlay
    public class GridDrawSystem : ModSystem
    {
        // Called after Terraria finishes drawing world tiles
        public override void PostDrawTiles()
        {
            Player player = Main.LocalPlayer;

            // Don't draw if player isn't loaded
            if (!player.active)
                return;

            // Get our custom player class
            GridPlayer gridPlayer = player.GetModPlayer<GridPlayer>();

            // Don't draw if overlay is disabled
            if (!gridPlayer.ShowGridOverlay)
                return;

            DrawVisibleGrid();
        }

        // Draws every visible grid tile on screen
        private void DrawVisibleGrid()
        {
            TileLockedServerConfig config = ModContent.GetInstance<TileLockedServerConfig>();

            // Terraria's built-in 1x1 white texture
            // We stretch this to create colored rectangles
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            // Convert our cell size from tiles to pixels
            // 1 Terraria tile = 16 pixels
            int cellPixelSize = GridWorldSystem.CellSizeTiles * 16;

            // Get mouse position in world coordinates
            Vector2 mouseWorld = Main.MouseWorld;

            // Convert mouse position into grid coordinates
            int hoverCellX = (int)(mouseWorld.X / cellPixelSize);
            int hoverCellY = (int)(mouseWorld.Y / cellPixelSize);

            Point hoveredCell = new Point(hoverCellX, hoverCellY);

            // Get current camera position
            int screenLeft = (int)Main.screenPosition.X;
            int screenTop = (int)Main.screenPosition.Y;

            // Calculate visible screen bounds
            int screenRight = screenLeft + Main.screenWidth;
            int screenBottom = screenTop + Main.screenHeight;

            // Determine which grid cells are visible
            int startCellX = screenLeft / cellPixelSize - 1;
            int endCellX = screenRight / cellPixelSize + 1;

            int startCellY = screenTop / cellPixelSize - 1;
            int endCellY = screenBottom / cellPixelSize + 1;

            // Start a drawing batch using world coordinates
            Main.spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.GameViewMatrix.TransformationMatrix
            );

            // Loop through every visible cell
            for (int cellX = startCellX; cellX <= endCellX; cellX++)
            {
                for (int cellY = startCellY; cellY <= endCellY; cellY++)
                {
                    Point cell = new Point(cellX, cellY);

                    // Check if this tile has already been purchased
                    bool unlocked = GridWorldSystem.UnlockedCells.Contains(cell);

                    // Skip purchased tiles completely
                    if (unlocked)
                        continue;

                    // Check if mouse is currently hovering this tile
                    bool isHovered = cell == hoveredCell;

                    // Convert cell coordinates into screen coordinates
                    Rectangle rect = new Rectangle(
                        cellX * cellPixelSize - (int)Main.screenPosition.X,
                        cellY * cellPixelSize - (int)Main.screenPosition.Y,
                        cellPixelSize,
                        cellPixelSize
                    );

                    //Selects the color for the unlocked and locked tiles.
                    Color fillColor = isHovered
                        ? GetGridColor(config.HoveredTileColor) * 0.35f
                        : GetGridColor(config.LockedTileColor) * 0.18f;
                        
                    // Draw tile fill
                    Main.spriteBatch.Draw(pixel, rect, fillColor);

                    // Draw tile border
                    DrawRectangleOutline(
                        pixel,
                        rect,
                        GetGridColor(config.GridLineColor) * 0.25f,
                        1
                    );
                }
                
            }

            // If hovering a locked tile, draw info about it
            DrawHoverInfo(hoveredCell);

            // Finish drawing
            Main.spriteBatch.End();
        }

        // Draws information about the hovered tile, such as distance from spawn and price
        private void DrawHoverInfo(Point hoveredCell)
        {
            if (GridWorldSystem.UnlockedCells.Contains(hoveredCell))
             return;

            int distance = GridWorldSystem.GetDistanceFromSpawn(hoveredCell);
            int price = GridWorldSystem.GetTilePriceCopper(hoveredCell);

            GridPlayer gridPlayer = Main.LocalPlayer.GetModPlayer<GridPlayer>();

            string text =
                $"Distance: {distance}\n" +
                $"Price: {FormatCoins(price)}\n" +
                $"Free tiles: {GridWorldSystem.FreeTiles}\n" +
                $"Use free tiles: {(GridWorldSystem.UseFreeTiles ? "ON" : "OFF")}";

            Vector2 position = Main.MouseScreen + new Vector2(20, 20);

            Vector2 textSize = Terraria.GameContent.FontAssets.MouseText.Value.MeasureString(text); 

            if (position.X + textSize.X > Main.screenWidth)
                position.X = Main.screenWidth - textSize.X - 20;

            if (position.Y + textSize.Y > Main.screenHeight)
                position.Y = Main.screenHeight - textSize.Y - 20;

            Utils.DrawBorderString(
            Main.spriteBatch,
            text,
            position,
            Color.White
            );
        }

        // Helper method to format copper into gold/silver/copper string
        private string FormatCoins(int copper)
        {
            int gold = copper / 10000;
            copper %= 10000;

            int silver = copper / 100;
            copper %= 100;

            if (gold > 0)
                return $"{gold}g {silver}s {copper}c";

            if (silver > 0)
                return $"{silver}s {copper}c";

            return $"{copper}c";
        }

        private Color GetGridColor(GridColorOptions option)
        {
            switch (option)
            {
                case GridColorOptions.Red:
                    return Color.Red;
                case GridColorOptions.Green:
                    return Color.Green;
                case GridColorOptions.Blue:
                    return Color.Blue;
                case GridColorOptions.Yellow:
                    return Color.Yellow;
                case GridColorOptions.Orange:
                    return Color.Orange;
                case GridColorOptions.Purple:
                    return Color.Purple;
                case GridColorOptions.Magenta:
                    return Color.Magenta;
                case GridColorOptions.Cyan:
                    return Color.Cyan;
                case GridColorOptions.White:
                    return Color.White;
                default:
                    return Color.White;
            }
        }
        
        // Draws a border around a rectangle
        private void DrawRectangleOutline(
            Texture2D pixel,
            Rectangle rect,
            Color color,
            int thickness)
        {
            // Top border
            Main.spriteBatch.Draw(
                pixel,
                new Rectangle(
                    rect.X,
                    rect.Y,
                    rect.Width,
                    thickness),
                color
            );

            // Bottom border
            Main.spriteBatch.Draw(
                pixel,
                new Rectangle(
                    rect.X,
                    rect.Y + rect.Height - thickness,
                    rect.Width,
                    thickness),
                color
            );

            // Left border
            Main.spriteBatch.Draw(
                pixel,
                new Rectangle(
                    rect.X,
                    rect.Y,
                    thickness,
                    rect.Height),
                color
            );

            // Right border
            Main.spriteBatch.Draw(
                pixel,
                new Rectangle(
                    rect.X + rect.Width - thickness,
                    rect.Y,
                    thickness,
                    rect.Height),
                color
            );
        }
    }
}