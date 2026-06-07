using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TileLocked.Systems;

namespace TileLocked.Players
{
    public class GridPlayer : ModPlayer
    {
        //Gives Guidebook on spawn
        private bool receivedGuidebook = false;

        // This variable is used to track whether the grid overlay should be shown or not. It is toggled by the keybind defined in the TileLocked class.
        public bool ShowGridOverlay = true;

        // This method is called to process player input. It checks if the toggle grid keybind has been pressed and toggles the ShowGridOverlay variable accordingly.
        public override void ProcessTriggers(Terraria.GameInput.TriggersSet triggersSet)
        {
            if (TileLocked.ToggleGridKeybind.JustPressed)
            {
                ShowGridOverlay = !ShowGridOverlay;
            }
            // Toggles whether free tiles are spent before coins.
            if (TileLocked.ToggleFreeTilesKeybind.JustPressed)
            {
                GridWorldSystem.UseFreeTiles = !GridWorldSystem.UseFreeTiles;

                string state = GridWorldSystem.UseFreeTiles ? "ON" : "OFF";
                Main.NewText($"Free tile spending: {state}", Color.Yellow);
            }
        
            // Toggles automatic tile buying when the player touches locked tiles.
            if (TileLocked.ToggleTouchBuyKeybind.JustPressed)
            {
                TouchBuyEnabled = !TouchBuyEnabled;

                Main.NewText(
                    $"Touch Buy: {(TouchBuyEnabled ? "ON" : "OFF")}",
                    TouchBuyEnabled ? Color.LimeGreen : Color.OrangeRed
                );
            }

            // Teleports the player to the nearest unlocked tile when the keybind is pressed.
            if (TileLocked.SafeTeleportKeybind.JustPressed)
            {
                SafeTeleportToUnlockedTile();
            }
        }
        
        // Finds the closest unlocked tile with solid ground and teleports the player there.
        private void SafeTeleportToUnlockedTile()
        {
            Point playerCell = new Point(
                (int)(Player.Center.X / (GridWorldSystem.CellSizeTiles * 16)),
                (int)(Player.Center.Y / (GridWorldSystem.CellSizeTiles * 16))
            );

            Point? bestCell = null;
            float bestDistance = float.MaxValue;

            // Search through all unlocked cells.
            foreach (Point cell in GridWorldSystem.UnlockedCells)
            {
                Vector2 worldPosition = new Vector2(
                    cell.X * GridWorldSystem.CellSizeTiles * 16,
                    cell.Y * GridWorldSystem.CellSizeTiles * 16
                );

                float distance = Vector2.Distance(Player.Center, worldPosition);

                if (distance < bestDistance && IsSafeStandingSpot(cell))
                {
                    bestDistance = distance;
                    bestCell = cell;
                }
            }

            if (bestCell.HasValue)
         {
                Vector2 teleportPosition = new Vector2(
                    bestCell.Value.X * GridWorldSystem.CellSizeTiles * 16,
                    bestCell.Value.Y * GridWorldSystem.CellSizeTiles * 16
                );

                Player.Teleport(teleportPosition, 1);

                Main.NewText("Safe teleported to nearest unlocked tile.", Color.LimeGreen);
            }
            else
            {
                Main.NewText("No safe unlocked tile found.", Color.Red);
            }
        }

        // Checks if a grid cell has a safe place for the player to stand.
        private bool IsSafeStandingSpot(Point cell)
        {
            int startTileX = cell.X * GridWorldSystem.CellSizeTiles;
            int startTileY = cell.Y * GridWorldSystem.CellSizeTiles;

            // Check every tile inside the grid cell.
            for (int x = startTileX; x < startTileX + GridWorldSystem.CellSizeTiles; x++)
            {
                for (int y = startTileY; y < startTileY + GridWorldSystem.CellSizeTiles; y++)
                {
                    // Make sure we're inside the world.
                    if (x < 0 || y < 0 || x >= Main.maxTilesX || y >= Main.maxTilesY)
                        continue;

                    Tile groundTile = Main.tile[x, y + 1];

                    // Safe spot needs solid ground below and empty space where player stands.
                    bool hasGround = groundTile.HasTile && Main.tileSolid[groundTile.TileType];

                    bool spaceClear =
                        !Main.tile[x, y].HasTile &&
                        !Main.tile[x, y - 1].HasTile &&
                        !Main.tile[x, y - 2].HasTile;

                    if (hasGround && spaceClear)
                        return true;
                }
            }

            return false;
        }
        
        // This method is called before the player's movement is updated. It checks if the player is currently in a locked cell and, if so, calls the HandleLockedTile method to apply the appropriate effects (in this case, slowing down the player's movement).
        public override void PreUpdateMovement()
        {
            // Check every grid cell that the player's body is touching.
            foreach (Point touchedCell in GetTouchedCells())
            {
                // If the touched tile is locked...
                if (!GridWorldSystem.UnlockedCells.Contains(touchedCell))
                {
                    // Attempt to buy it if Touch Buy is enabled.
                    TryTouchBuyCurrentTile(touchedCell);

                    // If it is still locked after attempting to buy,
                    // apply the locked tile movement effect.
                    if (!GridWorldSystem.UnlockedCells.Contains(touchedCell))
                    {
                        HandleLockedTile();
                    }
                }
            }

            // Handle click-and-drag buying.
            TryBuyHoverTile();
        
        }

        // Gets every grid cell the player's body is currently touching.
        private List<Point> GetTouchedCells()
        {
            List<Point> touchedCells = new List<Point>();

            int cellPixelSize = GridWorldSystem.CellSizeTiles * 16;

            int leftCell = Player.Hitbox.Left / cellPixelSize;
            int rightCell = Player.Hitbox.Right / cellPixelSize;
            int topCell = Player.Hitbox.Top / cellPixelSize;
            int bottomCell = Player.Hitbox.Bottom / cellPixelSize;

            for (int x = leftCell; x <= rightCell; x++)
            {
                for (int y = topCell; y <= bottomCell; y++)
                {
                    touchedCells.Add(new Point(x, y));
                }
            }

            return touchedCells;
        }
        // This variable tracks whether touch buying is enabled or not. When enabled, players can buy tiles by clicking on them while the grid overlay is active.
        public bool TouchBuyEnabled = false;
        
        // Applies a smooth pushback when the player enters locked territory.
        // This feels better than hard collision or heavy slowdown.
        private void HandleLockedTile()
        {
            // Find the closest unlocked cell to pull the player back toward.
            Point? nearestUnlockedCell = null;
            float bestDistance = float.MaxValue;

            foreach (Point unlockedCell in GridWorldSystem.UnlockedCells)
            {
                Vector2 unlockedWorldCenter = new Vector2(
                    unlockedCell.X * GridWorldSystem.CellSizeTiles * 16 + GridWorldSystem.CellSizeTiles * 8,
                    unlockedCell.Y * GridWorldSystem.CellSizeTiles * 16 + GridWorldSystem.CellSizeTiles * 8
                );

                float distance = Vector2.Distance(Player.Center, unlockedWorldCenter);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearestUnlockedCell = unlockedCell;
                }
            }

            // If no unlocked cell exists, just slow the player as a fallback.
            if (!nearestUnlockedCell.HasValue)
            {
                Player.velocity *= 0.85f;
                return;
            }

            // Center of the nearest unlocked cell.
            Vector2 targetPosition = new Vector2(
                nearestUnlockedCell.Value.X * GridWorldSystem.CellSizeTiles * 16 + GridWorldSystem.CellSizeTiles * 8,
                nearestUnlockedCell.Value.Y * GridWorldSystem.CellSizeTiles * 16 + GridWorldSystem.CellSizeTiles * 8
            );

            // Direction from player back toward unlocked land.
            Vector2 pushDirection = targetPosition - Player.Center;

            if (pushDirection.Length() > 1f)
            {
                pushDirection.Normalize();

                // Push strength. Increase slightly if it feels too weak.
                Player.velocity += pushDirection * 0.45f;

                // Prevent huge launch speeds.
                if (Player.velocity.Length() > 8f)
                {
                    Player.velocity = Vector2.Normalize(Player.velocity) * 8f;
                }
            }
        }

        private void TryBuyHoverTile()
        {
            
            if (!ShowGridOverlay)
                return;

            //Detect one clean click instead of triggering every frame.
            bool clickedThisFrame = Main.mouseLeft && !wasMouseLeftDown;
            wasMouseLeftDown = Main.mouseLeft;

            if(!Main.mouseLeft)
            {
                lastDraggedBuyCell = null;
                return;
            }

            int cellPixelSize = GridWorldSystem.CellSizeTiles * 16;

            Point hoverCell = new Point(
                (int)(Main.MouseWorld.X / cellPixelSize),
                (int)(Main.MouseWorld.Y / cellPixelSize)
            );

            if (lastDraggedBuyCell.HasValue && lastDraggedBuyCell.Value == hoverCell)
                return;
            
            lastDraggedBuyCell = hoverCell;
            
            if(GridWorldSystem.UnlockedCells.Contains(hoverCell))
                return;
            
            int price = GridWorldSystem.GetTilePriceCopper(hoverCell);

            BuyCell(hoverCell);
        }

        // Attempts to automatically buy the tile the player is currently standing in.
        // This is used when Touch Buy is enabled.
        private void TryTouchBuyCurrentTile(Point currentCell)
        {
            // Do nothing if Touch Buy is disabled.
            if (!TouchBuyEnabled)
            return;

            // Do not buy tiles that are already unlocked.
            if (GridWorldSystem.UnlockedCells.Contains(currentCell))
            return;

            // Reuse the same buying logic as clicking.
            BuyCell(currentCell);
        }

        // Handles actually buying/unlocking a cell.
        // This is shared by click-buy, drag-buy, and touch-buy.
        private bool BuyCell(Point cell)
        {
            // Do not buy tiles that are already unlocked.
            if (GridWorldSystem.UnlockedCells.Contains(cell))
                return false;

            int price = GridWorldSystem.GetTilePriceCopper(cell);

            // Spend a free tile first, but only if the toggle is enabled.
            if (GridWorldSystem.UseFreeTiles && GridWorldSystem.FreeTiles > 0)
            {
                GridWorldSystem.FreeTiles--;
                GridWorldSystem.UnlockCell(cell);

                Main.NewText($"Tile bought with 1 free tile. Free tiles left: {GridWorldSystem.FreeTiles}",Color.LimeGreen);

                return true;
            }

            // Otherwise try to buy with coins.
            if (Player.BuyItem(price))
            {
                GridWorldSystem.UnlockCell(cell);

                Main.NewText($"Tile bought for {FormatCoins(price)}!",Color.LimeGreen);

                return true;
            }

            Main.NewText($"Not enough money to buy tile! Price: {FormatCoins(price)}",Color.Red);

            return false;
        }
        
        // This variable is used to prevent multiple purchases from one click when dragging across multiple tiles.
        private Point? lastDraggedBuyCell = null;
        
        // Converts a copper value into readable Terraria money.
        // Example: 21530 copper becomes "2g 15s 30c".
        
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

        // Prevents purchase/error messages from printing multiple times from one click.
        private bool wasMouseLeftDown = false;

        // Runs when the player enters a world.
        public override void OnEnterWorld()
        {
            Main.NewText("TileLocked: Set your Grid Overlay key in Settings > Controls > Mod Controls.",Color.Yellow);

            Main.NewText($"Free tiles available: {GridWorldSystem.FreeTiles}. Free tile spending is {(GridWorldSystem.UseFreeTiles ? "ON" : "OFF")}.",Color.LimeGreen);

            if (!receivedGuidebook)
            {
                Player.QuickSpawnItem(Player.GetSource_Misc("TileLockedGuidebook"), ModContent.ItemType<Items.TileLockedGuidebook>());
                receivedGuidebook = true;
            }
        }

        // Saves player-specific data.
        // This is stored per character.
        public override void SaveData(TagCompound tag)
        {
            tag["TouchBuyEnabled"] = TouchBuyEnabled;
            tag["ReceivedGuidebook"] = receivedGuidebook;
        }

        // Loads player-specific data.
        public override void LoadData(TagCompound tag)
        {
            // TouchBuyEnabled defaults to false if not present in the save, so this will work for both new and old saves.    
            TouchBuyEnabled = tag.ContainsKey("TouchBuyEnabled")
                ? tag.GetBool("TouchBuyEnabled")
                : false;

            receivedGuidebook = tag.ContainsKey("ReceivedGuidebook")
                ? tag.GetBool("ReceivedGuidebook")
                : false;
        }        
    }
}