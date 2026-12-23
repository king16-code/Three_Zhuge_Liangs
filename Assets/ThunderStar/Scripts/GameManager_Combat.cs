using System.Collections.Generic;
using UnityEngine;

namespace ThunderStar
{
    public partial class GameManager
    {
        private static readonly Color ShotBlue = new Color(0.70f, 0.92f, 1f, 1f);
        private static readonly Color EnemyBoltWhite = new Color(1f, 0.96f, 0.92f, 1f);

        public void SpawnPlayerBullet(Vector2 origin, Vector2 direction)
        {
            GameObject go = new GameObject("Player Laser");
            go.transform.SetParent(runtimeRoot, false);
            go.transform.position = origin;
            Projectile projectile = go.AddComponent<Projectile>();
            projectile.Setup(this, true, direction.normalized * 20.5f, 0.10f, 14, "Laser_Blue", ShotBlue, 1.36f, 2.6f);
            playerShots.Add(projectile);
        }

        private void SpawnEnemyBolt(Vector2 origin, Vector2 velocity, float radius, float scale)
        {
            GameObject go = new GameObject("Enemy Bolt");
            go.transform.SetParent(runtimeRoot, false);
            go.transform.position = origin;
            Projectile projectile = go.AddComponent<Projectile>();
            projectile.Setup(this, false, velocity, radius, 0, "Enemy_Bolt", EnemyBoltWhite, scale, 7f);
            enemyShots.Add(projectile);
        }

        private void SpawnEnemyOrb(Vector2 origin, Vector2 velocity, float radius, float scale, Color tint)
        {
            GameObject go = new GameObject("Enemy Orb");
            go.transform.SetParent(runtimeRoot, false);
            go.transform.position = origin;
            Projectile projectile = go.AddComponent<Projectile>();
            projectile.Setup(this, false, velocity, radius, 0, string.Empty, tint, scale, 7f, ProceduralArt.Orb);
            enemyShots.Add(projectile);
        }

        public void FireEnemyFan(Vector3 origin, int count, float totalSpreadDegrees, float speed, float radius, float scale)
        {
            if (!IsPlaying || Player == null || !Player.gameObject.activeInHierarchy) return;
            Vector2 aim = Player.Position - (Vector2)origin;
            if (aim.sqrMagnitude < 0.001f) aim = Vector2.down;
            aim.Normalize();
            float baseAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            for (int i = 0; i < count; i++)
            {
                float offset = count == 1 ? 0f : Mathf.Lerp(-totalSpreadDegrees * 0.5f, totalSpreadDegrees * 0.5f, i / (float)(count - 1));
                float angle = (baseAngle + offset) * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SpawnEnemyBolt((Vector2)origin + dir * 0.34f, dir * speed, radius, scale);
            }
            if (Audio != null) Audio.PlayEnemyShot();
        }

        public void FireEnemyRing(Vector3 origin, int count, float speed, float offsetRadians, float radius)
        {
            if (!IsPlaying) return;
            for (int i = 0; i < count; i++)
            {
                float angle = offsetRadians + Mathf.PI * 2f * i / count;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SpawnEnemyOrb((Vector2)origin + dir * 0.48f, dir * speed, radius, 1.06f, Color.white);
            }
            if (Audio != null) Audio.PlayEnemyShot();
        }

        public void FireEnemySpiral(Vector3 origin, float baseAngle, float speed, float radius, int arms)
        {
            if (!IsPlaying) return;
            Color tint = arms >= 4 ? new Color(1f, 0.76f, 0.95f, 1f) : new Color(1f, 0.91f, 0.82f, 1f);
            for (int i = 0; i < arms; i++)
            {
                float angle = baseAngle + Mathf.PI * 2f * i / arms;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SpawnEnemyOrb((Vector2)origin + dir * 0.55f, dir * speed, radius, 1.02f, tint);
            }
        }

        private void SpawnEnemy(EnemyKind kind, float x, float spawnY, float anchorY)
        {
            enemySerial++;
            GameObject go = new GameObject(kind + " " + enemySerial.ToString("00"));
            go.transform.SetParent(runtimeRoot, false);
            Enemy enemy = go.AddComponent<Enemy>();
            enemy.Init(this, kind, x, spawnY, anchorY, WaveIndex);
            enemies.Add(enemy);
        }

        private void UpdateCollisions(float dt)
        {
            if (Player == null || !Player.gameObject.activeInHierarchy) return;
            Vector2 playerPos = Player.transform.position;

            // Friendly lasers versus hostile ships and the boss.
            for (int i = playerShots.Count - 1; i >= 0; i--)
            {
                Projectile shot = playerShots[i];
                if (shot == null || !shot.alive) continue;
                Vector2 bulletPos = shot.transform.position;
                bool consumed = false;
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    Enemy enemy = enemies[j];
                    if (enemy == null || !enemy.alive) continue;
                    float sum = shot.radius + enemy.radius;
                    if (((Vector2)enemy.transform.position - bulletPos).sqrMagnitude <= sum * sum)
                    {
                        shot.Kill();
                        SpawnHitSpark(bulletPos, new Color(0.46f, 0.86f, 1f, 0.95f), 0.34f);
                        enemy.TakeDamage(shot.damage);
                        if (Audio != null && Random.value < 0.35f) Audio.PlayHit();
                        consumed = true;
                        break;
                    }
                }
                if (consumed) continue;
                if (Boss != null && Boss.TestHit(bulletPos, shot.radius))
                {
                    shot.Kill();
                    SpawnHitSpark(bulletPos, new Color(1f, 0.72f, 0.42f, 0.95f), 0.46f);
                    Boss.TakeDamage(shot.damage);
                    if (Audio != null && Random.value < 0.25f) Audio.PlayHit();
                }
            }

            // Enemy bullets versus the player.
            if (InvulnerableTimer <= 0f && !VictoryPending && Player.gameObject.activeInHierarchy)
            {
                for (int i = enemyShots.Count - 1; i >= 0; i--)
                {
                    Projectile shot = enemyShots[i];
                    if (shot == null || !shot.alive) continue;
                    float sum = shot.radius + PlayerController.HitRadius;
                    if (((Vector2)shot.transform.position - playerPos).sqrMagnitude <= sum * sum)
                    {
                        shot.Kill();
                        PlayerHit();
                        if (State != GameState.Playing || InvulnerableTimer > 0f) break;
                    }
                }
            }

            // Ship collisions with enemy hulls.
            if (State == GameState.Playing && !VictoryPending && Player.gameObject.activeInHierarchy)
            {
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    Enemy enemy = enemies[j];
                    if (enemy == null || !enemy.alive) continue;
                    float sum = enemy.radius + 0.25f;
                    if (((Vector2)enemy.transform.position - playerPos).sqrMagnitude <= sum * sum)
                    {
                        enemy.Ram();
                        PlayerHit();
                        if (State != GameState.Playing) return;
                        break;
                    }
                }
                if (Boss != null && Boss.Entered && !Boss.Defeated)
                {
                    Vector2 d = playerPos - (Vector2)Boss.transform.position;
                    if ((d.x * d.x) / (3.10f * 3.10f) + (d.y * d.y) / (1.35f * 1.35f) <= 1f)
                    {
                        PlayerHit();
                    }
                }
            }

            // Collect magnetised power-ups.
            if (State != GameState.Playing) return;
            playerPos = Player.transform.position;
            for (int i = pickups.Count - 1; i >= 0; i--)
            {
                Pickup pickup = pickups[i];
                if (pickup == null || !pickup.alive) continue;
                if (((Vector2)pickup.transform.position - playerPos).sqrMagnitude <= 0.74f * 0.74f)
                {
                    PickupKind kind = pickup.kind;
                    pickup.alive = false;
                    Destroy(pickup.gameObject);
                    CollectPickup(kind);
                }
            }
        }

        private void AddScore(int points)
        {
            Score += points;
            if (Score > HighScore) HighScore = Score;
        }

        public void OnEnemyKilled(Enemy enemy, bool byPlayer)
        {
            if (enemy == null) return;
            Vector3 position = enemy.transform.position;
            Color explosionColor;
            float size;
            switch (enemy.kind)
            {
                case EnemyKind.Scout: explosionColor = new Color(1f, 0.47f, 0.25f); size = 0.95f; break;
                case EnemyKind.Striker: explosionColor = new Color(0.56f, 1f, 0.62f); size = 1.10f; break;
                case EnemyKind.Tank: explosionColor = new Color(0.56f, 0.64f, 1f); size = 1.55f; break;
                default: explosionColor = new Color(1f, 0.36f, 0.28f); size = 1.75f; break;
            }
            Explode(position, size, explosionColor);
            if (Audio != null) Audio.PlayExplosion(size);
            enemies.Remove(enemy);
            if (!byPlayer || VictoryPending) return;

            Combo++;
            if (Combo > MaxCombo) MaxCombo = Combo;
            ComboTimer = 3.0f;
            float multiplier = 1f + Mathf.Min(Combo, 20) * 0.05f;
            AddScore(Mathf.RoundToInt(enemy.scoreValue * multiplier));

            killsSinceDrop++;
            float chance = enemy.dropChance;
            if (killsSinceDrop >= 4) chance = 1f;
            if (Random.value < chance && pickups.Count < 5)
            {
                killsSinceDrop = 0;
                PickupKind kind = NextPickupKind();
                SpawnPickup(position, kind);
            }
        }

        private PickupKind NextPickupKind()
        {
            PickupKind[] cycle =
            {
                PickupKind.Weapon, PickupKind.Shield, PickupKind.Weapon, PickupKind.Weapon, PickupKind.Life,
                PickupKind.Weapon, PickupKind.Shield, PickupKind.Weapon, PickupKind.Weapon
            };
            PickupKind kind = cycle[pickupSequence % cycle.Length];
            pickupSequence++;
            if (kind == PickupKind.Weapon && WeaponLevel >= 5) kind = ShieldCharges < 2 ? PickupKind.Shield : (Lives < 5 ? PickupKind.Life : PickupKind.Weapon);
            if (kind == PickupKind.Shield && ShieldCharges >= 2) kind = WeaponLevel < 5 ? PickupKind.Weapon : PickupKind.Life;
            if (kind == PickupKind.Life && Lives >= 5) kind = WeaponLevel < 5 ? PickupKind.Weapon : PickupKind.Shield;
            return kind;
        }

        private void SpawnPickup(Vector3 position, PickupKind kind)
        {
            GameObject go = new GameObject("Powerup " + kind);
            go.transform.SetParent(runtimeRoot, false);
            Pickup pickup = go.AddComponent<Pickup>();
            pickup.Setup(this, kind, new Vector3(position.x, Mathf.Clamp(position.y, -3.5f, 5.2f), 0f));
            pickups.Add(pickup);
            SpawnFx(ProceduralArt.Ring, position, new Color(1f, 0.9f, 0.6f, 0.8f), 0.25f, 2.1f, 0.35f, Vector3.zero, -120f, 30);
        }

        private void CollectPickup(PickupKind kind)
        {
            if (!IsPlaying) return;
            Vector3 pos = Player.transform.position;
            if (kind == PickupKind.Weapon)
            {
                if (WeaponLevel < 5)
                {
                    WeaponLevel++;
                    ShowToast("武器升级  ·  WEAPON BOOST  LV." + WeaponLevel, 1.65f, Gold);
                }
                else
                {
                    AddScore(2000);
                    ShowToast("火力已满  ·  MAX POWER  +2000", 1.65f, Gold);
                }
                Explode(pos, 0.72f, new Color(0.32f, 0.72f, 1f));
            }
            else if (kind == PickupKind.Shield)
            {
                if (ShieldCharges < 2)
                {
                    ShieldCharges++;
                    ShowToast("能量护盾  ·  ENERGY SHIELD  x" + ShieldCharges, 1.65f, Cyan);
                }
                else
                {
                    AddScore(1500);
                    ShowToast("护盾已满  ·  SHIELD MAX  +1500", 1.65f, Cyan);
                }
                if (Audio != null) Audio.PlayShieldUp();
                Explode(pos, 0.72f, new Color(0.35f, 0.92f, 0.58f));
                SpawnFx(ProceduralArt.Ring, pos, new Color(0.35f, 0.92f, 1f, 0.9f), 0.3f, 2.8f, 0.45f, Vector3.zero, 190f, 30);
            }
            else
            {
                if (Lives < 5)
                {
                    Lives++;
                    ShowToast("额外战机  ·  EXTRA FIGHTER", 1.65f, new Color(1f, 0.46f, 0.44f, 1f));
                }
                else
                {
                    AddScore(3000);
                    ShowToast("编队已满  ·  EXTRA BONUS  +3000", 1.65f, new Color(1f, 0.46f, 0.44f, 1f));
                }
                Explode(pos, 0.72f, new Color(1f, 0.42f, 0.42f));
            }
            if (Audio != null) Audio.PlayPickup();
            Shake(0.10f, 0.12f);
            UpdateHudNow();
        }

        private void PlayerHit()
        {
            if (!IsPlaying || InvulnerableTimer > 0f || VictoryPending) return;
            Vector3 pos = Player.transform.position;
            if (ShieldCharges > 0)
            {
                ShieldCharges--;
                InvulnerableTimer = 1.35f;
                Combo = 0;
                Explode(pos, 1.15f, new Color(0.35f, 0.86f, 1f));
                SpawnFx(ProceduralArt.Ring, pos, new Color(0.45f, 0.92f, 1f, 0.95f), 0.45f, 4.6f, 0.46f, Vector3.zero, 240f, 30);
                if (Audio != null) Audio.PlayShieldBreak();
                Shake(0.30f, 0.24f);
                ShowToast("护盾吸收冲击  ·  SHIELD ABSORBED", 1.45f, Cyan);
                UpdateHudNow();
                return;
            }

            Lives--;
            Combo = 0;
            ComboTimer = 0f;
            Explode(pos, 1.9f, new Color(0.68f, 0.88f, 1f));
            Explode(pos, 1.0f, new Color(1f, 0.53f, 0.25f));
            if (Audio != null) Audio.PlayPlayerDown();
            Shake(0.66f, 0.44f);
            ClearEnemyShots();
            if (Lives <= 0)
            {
                Player.gameObject.SetActive(false);
                UpdateHudNow();
                FinishRun(false);
                return;
            }
            WeaponLevel = Mathf.Max(1, WeaponLevel - 1);
            InvulnerableTimer = 2.5f;
            Player.ResetForGame(new Vector3(0f, -4.65f, 0f));
            ShowToast("战机受损  ·  WEAPONS ONLINE", 1.75f, new Color(1f, 0.55f, 0.42f, 1f));
            UpdateHudNow();
        }

        private void ClearEnemyShots()
        {
            for (int i = 0; i < enemyShots.Count; i++)
            {
                if (enemyShots[i] != null) enemyShots[i].Kill();
            }
            enemyShots.Clear();
        }

        private FxSprite SpawnFx(Sprite sprite, Vector3 position, Color color, float startScale, float endScale, float life, Vector3 velocity, float spin, int sortingOrder, float damping = 0f)
        {
            if (fxRoot == null) return null;
            GameObject go = new GameObject("FX " + sprite.name);
            go.transform.SetParent(fxRoot, false);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            FxSprite fx = go.AddComponent<FxSprite>();
            fx.Setup(sprite, color, startScale, endScale, life, velocity, spin, sortingOrder, damping);
            return fx;
        }

        public void SpawnMuzzleFlash(Vector2 position)
        {
            SpawnFx(ProceduralArt.Glow, position, new Color(0.45f, 0.83f, 1f, 0.62f), 0.25f, 0.62f, 0.075f, Vector3.zero, 0f, 25);
        }

        public void SpawnEngineTrail(Vector3 position)
        {
            Color c = Random.value < 0.55f ? new Color(0.28f, 0.72f, 1f, 0.52f) : new Color(0.58f, 0.90f, 1f, 0.42f);
            Vector3 velocity = new Vector3(Random.Range(-0.22f, 0.22f), Random.Range(-2.4f, -1.4f), 0f);
            SpawnFx(ProceduralArt.Dot, position, c, Random.Range(0.20f, 0.34f), 0.03f, Random.Range(0.24f, 0.42f), velocity, 0f, 18, 1.3f);
        }

        private void SpawnHitSpark(Vector2 position, Color color, float size)
        {
            SpawnFx(ProceduralArt.Dot, position, color, 0.38f * size, 0.05f, 0.11f, new Vector3(Random.Range(-0.4f, 0.4f), 0.5f, 0f), 0f, 33);
            SpawnFx(ProceduralArt.Glow, position, new Color(color.r, color.g, color.b, 0.52f), 0.25f * size, 0.56f * size, 0.10f, Vector3.zero, 0f, 31);
        }

        public void Explode(Vector3 position, float size, Color primary)
        {
            Color hot = Color.Lerp(primary, Color.white, 0.55f);
            SpawnFx(ProceduralArt.Glow, position, new Color(hot.r, hot.g, hot.b, 0.84f), 0.32f * size, 2.35f * size, 0.30f, Vector3.zero, 32f, 34);
            SpawnFx(ProceduralArt.Ring, position, new Color(primary.r, primary.g, primary.b, 0.90f), 0.25f * size, 3.15f * size, 0.42f, Vector3.zero, -80f, 33);
            SpawnFx(ProceduralArt.Spark, position, new Color(hot.r, hot.g, hot.b, 0.96f), 0.42f * size, 1.35f * size, 0.24f, Vector3.zero, Random.Range(-150f, 150f), 35);
            int count = Mathf.RoundToInt(7f + 5f * size);
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(2.2f, 6.1f) * (0.75f + size * 0.25f);
                Vector3 velocity = new Vector3(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed, 0f);
                Color c = Color.Lerp(primary, hot, Random.value);
                float dotScale = Random.Range(0.20f, 0.42f) * Mathf.Sqrt(size);
                SpawnFx(ProceduralArt.Dot, position, c, dotScale, 0.025f, Random.Range(0.38f, 0.86f), velocity, Random.Range(-220f, 220f), 34, 2.2f);
            }
        }

        public void OnBossPhaseChanged(int phase)
        {
            if (!IsPlaying) return;
            if (Audio != null) Audio.PlayZap();
            Shake(0.38f, 0.30f);
            if (Boss != null)
            {
                Explode(Boss.transform.position, 1.5f, phase == 2 ? new Color(1f, 0.55f, 0.22f) : new Color(1f, 0.32f, 0.30f));
            }
            ShowToast(phase == 2 ? "PHASE II  //  FURY UNLEASHED" : "PHASE III  //  FINAL OVERDRIVE", 2.0f, new Color(1f, 0.47f, 0.31f, 1f));
        }
    }
}
