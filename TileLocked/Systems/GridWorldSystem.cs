using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using TileLocked.Configs;

namespace TileLocked.Systems
{
    // Handles world-wide TileLocked data:
    // - Unlocked grid cells
    // - Spawn unlocked area
    // - Shared free tile pool
    // - Tile pricing
    // - World save/load
    public class GridWorldSystem : ModSystem
    {
        // =========================================================
        // Defaults
        // =========================================================

        public const int DefaultStartingFreeTiles = 200;

        // 5 radius each direction creates a 10x10 unlocked spawn area.
        public const int StartingRadius = 5;

        // Static world-size ratios.
        // These are NOT config-controlled right now.
        public const float SmallWorldPriceRatio = 1f;
        public const float MediumWorldPriceRatio = 0.65625f;
        public const float LargeWorldPriceRatio = 0.5f;

        // =========================================================
        // Config-controlled settings
        // =========================================================

        // Tile size comes from the server config.
        // Default should be 3 in TileLockedServerConfig.cs.
        
        public static int DefaultCellSizeTiles = 3;
        public static int CellSizeTiles = DefaultCellSizeTiles;

        // Copper increase comes from the server config.
        // Default should be 30 in TileLockedServerConfig.cs.
        public static int PriceIncreaseCopper =>
            ModContent.GetInstance<TileLockedServerConfig>().PriceIncreaseCopper;

        // =========================================================
        // World data
        // =========================================================

        // All bought/unlocked grid cells for this world.
        public static HashSet<Point> UnlockedCells = new HashSet<Point>();

        // Spawn cell for this world.
        public static Point SpawnCell;

        // Shared free tile pool for this world.
        public static int FreeTiles = DefaultStartingFreeTiles;

        // Shared toggle for whether free tiles are spent before coins.
        public static bool UseFreeTiles = true;

        // =========================================================
        // World load/unload
        // =========================================================

        // Runs whenever a world starts loading.
        // Important: clears static data so another world's data cannot leak in.
        public override void OnWorldLoad()
        {
            UnlockedCells.Clear();

            CellSizeTiles = DefaultCellSizeTiles;

            FreeTiles = DefaultStartingFreeTiles;
            UseFreeTiles = true;

            SpawnCell = new Point(
                Main.spawnTileX / CellSizeTiles,
                Main.spawnTileY / CellSizeTiles
            );

            CreateStartingArea();
        }

        // Runs whenever a world is unloaded.
        // Clears static data to prevent world-to-world carryover bugs.
        public override void OnWorldUnload()
        {
            UnlockedCells.Clear();

            FreeTiles = DefaultStartingFreeTiles;
            UseFreeTiles = true;
            SpawnCell = Point.Zero;
        }

        // =========================================================
        // Starting area
        // =========================================================

        // Creates the starting 10x10 unlocked area around spawn.
        private void CreateStartingArea()
        {
            for (int x = -StartingRadius; x < StartingRadius; x++)
            {
                for (int y = -StartingRadius; y < StartingRadius; y++)
                {
                    UnlockCell(new Point(
                        SpawnCell.X + x,
                        SpawnCell.Y + y
                    ));
                }
            }
        }

        // Unlocks a single cell.
        public static void UnlockCell(Point cell)
        {
            if (!UnlockedCells.Contains(cell))
            {
                UnlockedCells.Add(cell);
            }
        }

        // =========================================================
        // Pricing
        // =========================================================

        // Calculates Manhattan distance from spawn.
        public static int GetDistanceFromSpawn(Point cell)
        {
            return Math.Abs(cell.X - SpawnCell.X)
                 + Math.Abs(cell.Y - SpawnCell.Y);
        }

        // Calculates the price of a tile.
        public static int GetTilePriceCopper(Point cell)
        {
            int distance = GetDistanceFromSpawn(cell);
            float ratio = GetWorldPriceRatio();

            int price = (int)Math.Round(
                distance * PriceIncreaseCopper * ratio
            );

            return Math.Max(1, price);
        }

        // Returns the correct static ratio based on world size.
        private static float GetWorldPriceRatio()
        {
            if (Main.maxTilesX <= 4200)
                return SmallWorldPriceRatio;

            if (Main.maxTilesX <= 6400)
                return MediumWorldPriceRatio;

            return LargeWorldPriceRatio;
        }

        // =========================================================
        // Save/load
        // =========================================================

        // Saves world-specific TileLocked data.
        public override void SaveWorldData(TagCompound tag)
        {
            List<string> savedCells = new List<string>();

            // Save each unlocked cell as "x,y".
            foreach (Point cell in UnlockedCells)
            {
                savedCells.Add($"{cell.X},{cell.Y}");
            }

            tag["UnlockedCells"] = savedCells;

            tag["SpawnCellX"] = SpawnCell.X;
            tag["SpawnCellY"] = SpawnCell.Y;

            tag["FreeTiles"] = FreeTiles;
            tag["UseFreeTiles"] = UseFreeTiles;
            tag["CellSizeTiles"] = CellSizeTiles;
        }

        // Loads world-specific TileLocked data.
        public override void LoadWorldData(TagCompound tag)
        {
            // If this world has never saved TileLocked data before,
            // force fresh defaults so another world cannot leak into it.
            bool isNewTileLockedWorld = !tag.ContainsKey("UnlockedCells");

            if (isNewTileLockedWorld)
            {
                FreeTiles = DefaultStartingFreeTiles;
                UseFreeTiles = true;
            }

            UnlockedCells.Clear();

            CellSizeTiles = tag.ContainsKey("CellSizeTiles")
                ? tag.GetInt("CellSizeTiles")
                : DefaultCellSizeTiles;

            // Always calculate spawn based on the current world's spawn.
            SpawnCell = new Point(
                Main.spawnTileX / CellSizeTiles,
                Main.spawnTileY / CellSizeTiles
            );

            // Load unlocked cells if this world has saved TileLocked data.
            if (tag.ContainsKey("UnlockedCells"))
            {
                foreach (string savedCell in tag.GetList<string>("UnlockedCells"))
                {
                    string[] parts = savedCell.Split(',');

                    int x = int.Parse(parts[0]);
                    int y = int.Parse(parts[1]);

                    UnlockedCells.Add(new Point(x, y));
                }
            }

            // If no cells loaded, create the default 10x10 spawn area.
            if (UnlockedCells.Count == 0)
            {
                CreateStartingArea();
            }

            // Free tiles are saved per world.
            // New worlds start with DefaultStartingFreeTiles.
            FreeTiles = tag.ContainsKey("FreeTiles")
                ? tag.GetInt("FreeTiles")
                : DefaultStartingFreeTiles;

            UseFreeTiles = tag.ContainsKey("UseFreeTiles")
                ? tag.GetBool("UseFreeTiles")
                : true;

                Main.NewText($"DEBUG LoadWorldData FreeTiles: {FreeTiles}", Color.Yellow);
        }
    }
}