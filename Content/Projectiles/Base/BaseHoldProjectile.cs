using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;

//thank you calamity i love you more than examplemod
namespace AARMod.Content.Projectiles.Base
{
    public abstract class  BaseHoldProjectile : ModProjectile
    {
        public Player Owner => Main.player[Projectile.owner];

        public abstract int AssociatedItemID { get; }

        public abstract int IntendedProjectileType { get; }
        public static Dictionary<int, int> ItemProjectileRelationship = new();

        public static void LoadAll()
        {
            ItemProjectileRelationship = new Dictionary<int, int>();

            Type[] types = AssemblyManager.GetLoadableTypes(AARMod.Instance.Code);
            foreach (Type type in types)
            {
                // abstract classes can't be instantiated, so skip them
                if (type.IsAbstract) 
                    continue;

                if (type.IsSubclassOf(typeof(BaseHoldProjectile)))
                {
                    BaseHoldProjectile instance = Activator.CreateInstance(type) as BaseHoldProjectile;
                    ItemProjectileRelationship[instance.AssociatedItemID] = instance.IntendedProjectileType;
                }
            }
        }

        public static void CheckForEveryHoldout(Player player)
        {
            foreach (int itemID in ItemProjectileRelationship.Keys)
            {
                Item heldItem = player.ActiveItem();
                if (heldItem.type != itemID)
                    continue;
                bool bladeIsPresent = false;
                int holdoutType = ItemProjectileRelationship[itemID];
                foreach (Projectile p in Main.ActiveProjectiles)
                {
                    if (p.type != holdoutType || p.owner != player.whoAmI)
                        continue;

                    bladeIsPresent = true;
                    break;
                }

                if (Main.myPlayer == player.whoAmI && !bladeIsPresent)
                {
                    int damage = player.GetWeaponDamage(heldItem);
                    float kb = player.GetWeaponKnockback(heldItem, heldItem.knockBack);
                    Projectile.NewProjectile(player.GetSource_ItemUse(heldItem), player.Center, Vector2.Zero, holdoutType, damage, kb, player.whoAmI);
                }
            }
        }

        public sealed override void AI()
        {
            CheckForEveryHoldout(Owner);
            if (Owner.ActiveItem().type != AssociatedItemID || Owner.CCed || !Owner.active || Owner.dead)
            {
                Projectile.Kill();
                return;
            }
            SafeAI();
        }

        public virtual void SafeAI() { }
    }

}