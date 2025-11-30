using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AARMod.Content.Projectiles.Weapon.Melee
{
    public class AbyssalTwilightProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 28;
        }
        public override void SetDefaults()
        {
            Projectile.width = 68;
            Projectile.height = 64;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ownerHitCheck = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
           target.immune[Projectile.owner] = 5;
        }
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            float num = 1.57079637f;    // Ensures correct rotation of projectile when the direction you face is switched
            Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true);

            num = 0f;
            if (Projectile.spriteDirection == -1)
            {
                num = 3.14159265274f;   // Ensures correct rotation of projectile when the direction you face is switched
            }
            if (++Projectile.frame >= Main.projFrames[Projectile.type]) // animation
            {
                Projectile.frame = 0;
            }
            // actual swing logic
            if (Main.myPlayer == Projectile.owner)
            {
                if (player.channel && !player.noItems && !player.CCed)
                {
                    float scaleFactor6 = 1f;
                    if (player.inventory[player.selectedItem].shoot == Projectile.type)
                    {
                        scaleFactor6 = player.inventory[player.selectedItem].shootSpeed * Projectile.scale;
                    }
                    Vector2 vector13 = Main.MouseWorld - vector;
                    vector13.Normalize();
                    if (vector13.HasNaNs())
                    {
                        vector13 = Vector2.UnitX * (float)player.direction;
                    }
                    vector13 *= scaleFactor6;
                    if (vector13.X != Projectile.velocity.X || vector13.Y != Projectile.velocity.Y)
                    {
                        Projectile.netUpdate = true;
                    }
                    Projectile.velocity = vector13;
                }
                else
                {
                    Projectile.Kill();
                }
                Vector2 vector14 = Projectile.Center + Projectile.velocity * 3f; // Declare vectors to spawn dust along
                Lighting.AddLight(vector14, 0.8f, 0.8f, 0.8f); // Generate light source
                if (Main.rand.Next(3) == 0) // spawn dust and make it have no gravity
                {                                           // dust properties below
                    int num30 = Dust.NewDust(vector14 - Projectile.Size / 2f, Projectile.width, Projectile.height, 63, Projectile.velocity.X, Projectile.velocity.Y, 100, default(Color), 2f);
                    Main.dust[num30].noGravity = true;
                    Main.dust[num30].position -= Projectile.velocity;
                }
            }
                Projectile.position = player.RotatedRelativePoint(player.MountedCenter, true) - Projectile.Size / 2f;
                Projectile.rotation = Projectile.velocity.ToRotation() + num;
                Projectile.spriteDirection = Projectile.direction;
                Projectile.timeLeft = 2;
                player.ChangeDir(Projectile.direction);
                player.heldProj = Projectile.whoAmI;
                player.itemTime = 2;
                player.itemAnimation = 2;
                player.itemRotation = (float)Math.Atan2((double)(Projectile.velocity.Y * (float)Projectile.direction), (double)(Projectile.velocity.X * (float)Projectile.direction));
        }
    }
}
