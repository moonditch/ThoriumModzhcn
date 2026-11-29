using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumModzhcn.LocalizationPatch.ThoriumRework
{
   
    public class OrnateBigInstrumentMistime : ModPlayer
    {
       
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ModLoader.HasMod("ThoriumRework");
        }

        private bool ShouldPatch(Item item)
        {
            if (item == null || item.IsAir || item.ModItem is not BigInstrumentItemBase)
                return false;

            return Player.GetThoriumPlayer().setOrnate;
        }

        public override bool PreItemCheck()
        {
            if (Main.myPlayer != Player.whoAmI)
                return true;

            if (!ShouldPatch(Player.HeldItem))
                return true;

            if (Player.itemAnimation == 0 && Player.itemTime > 0)
            {
                Player.itemTime = 0;
                Player.itemTimeMax = 0;
            }

            return true;
        }

        public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (Main.myPlayer != Player.whoAmI)
                return;

            if (!ShouldPatch(item))
                return;

            ThoriumPlayer bard = Player.GetThoriumPlayer();
            if (Player.altFunctionUse == 2)
                bard.bardTimerRight = true;
            else
                bard.bardTimer = true;
        }
    }
}
