using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AARMod.Content.Items.Weapons.Melee
{
    // Idea for this:
    // fast swinging "Terragrim" or "Arkhalis" esque sword, basically polar opposite of Blazing Dawn (which would be a slow charged-based weapon)

    public class AbyssalTwilight : ModItem
    {
        // The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.AARMod.hjson' file.
        public override void SetDefaults()
        {
            Item.damage = 19;
            Item.DamageType = DamageClass.Melee;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 14;
            Item.useAnimation = 14; 
            Item.knockBack = 6; 
            Item.shootSpeed = 20; //Adjusts slash distance from player, NOT atk speed
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1; // currently only plays once...
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<Content.Projectiles.Weapon.Melee.AbyssalTwilightProj>(); // go to the file to see how it works
            Item.noMelee = true; // to prevent the actual sword from attacking, despite the fact it isn't "visually" there. (leaving this in case i wish to do another sword like this)
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            //todo add proper recipe later.
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.DirtBlock, 10);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
