using System.Diagnostics.Eventing.Reader;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AARMod.Content.Items.Weapons.Melee
{ 
	public class DiamondSaber : ModItem
	{
		public bool RMBchannel = false;
        public override void SetDefaults()
		{
            Item.width = 40;
            Item.height = 40;
            Item.damage = 23;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 34;
			Item.channel = true;
			Item.useAnimation = 34;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 4;
			Item.value = Item.buyPrice(0,1,30,0);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}

		public override bool AltFunctionUse(Terraria.Player player) => true;


        public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.Diamond, 12);
            recipe.AddIngredient(ItemID.PlatinumBar, 8);
            recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
	}
}
