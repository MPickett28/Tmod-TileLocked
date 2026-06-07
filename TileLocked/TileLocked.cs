using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace TileLocked
{
    public class TileLocked : Mod
    {
        //This creates the option to toggle the grid overlay on and off. 
		public static ModKeybind ToggleGridKeybind { get; private set; }

		// This creates the option to toggle free tile spending on and off.
		public static ModKeybind ToggleFreeTilesKeybind { get; private set; }

		// This creates the option to toggle touch buying on and off.
		public static ModKeybind ToggleTouchBuyKeybind { get; private set; }

		public static ModKeybind SafeTeleportKeybind { get; private set; }

        //This method is called when the mod is loaded. It registers a keybind for toggling the grid overlay.
		public override void Load()
        {
            // Register a keybind for toggling the grid overlay. The keybind is set to "G" by default.
			ToggleGridKeybind = KeybindLoader.RegisterKeybind(this, "Toggle Grid Overlay", "G");

			ToggleFreeTilesKeybind = KeybindLoader.RegisterKeybind(this, "Toggle Free Tile Spending", "H");

			ToggleTouchBuyKeybind = KeybindLoader.RegisterKeybind(this, "Toggle Touch Buy", "T");

			SafeTeleportKeybind = KeybindLoader.RegisterKeybind(this, "Safe Teleport", "C");
        }

        //This method is called when the mod is unloaded. It sets the ToggleGridKeybind to null to clean up resources.
		public override void Unload()
        {
            ToggleGridKeybind = null;
			
			ToggleFreeTilesKeybind = null;
			
			ToggleTouchBuyKeybind = null;

			SafeTeleportKeybind = null;
        }
		
    }
	
}
