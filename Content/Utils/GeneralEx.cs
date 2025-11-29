using AARMod.Content;
using Terraria;

namespace AARMod
{
    public static partial class GeneralEx
    {
        public static Item ActiveItem(this Player player) => Main.mouseItem.IsAir ? player.HeldItem : Main.mouseItem;
    }
}