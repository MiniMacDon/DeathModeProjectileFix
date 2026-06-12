using Terraria;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;

namespace DeathModeProjectileFix
{
    public class ProjectileFix : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.hostile && !projectile.friendly)
            {
                Player target = Main.player[Player.FindClosest(projectile.Center, 1, 1)];

                if (target != null && target.active)
                {
                    Vector2 toPlayer = target.Center - projectile.Center;
                    float distance = toPlayer.Length();

                    if (distance < 1600f)
                    {
                        float speed = projectile.velocity.Length();

                        if (speed > 0.5f)
                        {
                            Vector2 currentDir = Vector2.Normalize(projectile.velocity);
                            Vector2 playerDir = Vector2.Normalize(toPlayer);

                            float alignment = Vector2.Dot(currentDir, playerDir);

                            // only adjust if already roughly aimed at player
                            if (alignment > 0.7f)
                            {
                                Vector2 desiredVelocity = playerDir * speed;
                                projectile.velocity = Vector2.Lerp(projectile.velocity, desiredVelocity, 0.6f);
                            }
                        }
                    }
                }

                projectile.tileCollide = false;
            }
        }
    }
}